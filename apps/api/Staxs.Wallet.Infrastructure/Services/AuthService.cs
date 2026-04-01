using Microsoft.EntityFrameworkCore;
using Staxs.Wallet.Application.DTOs.Auth;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using System.Text.Json;

namespace Staxs.Wallet.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IWalletService _walletService;

    public AuthService(AppDbContext context, IJwtService jwtService, IWalletService walletService)
    {
        _context = context;
        _jwtService = jwtService;
        _walletService = walletService;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Check if user already exists
        if (await _context.Users.AnyAsync(u => u.Email == request.Email))
            throw new InvalidOperationException("User with this email already exists");

        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            throw new InvalidOperationException("User with this username already exists");

        // Create user
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = request.Email,
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.User,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Create wallet accounts for the user
        await _walletService.CreateWalletAccountsForUserAsync(user.Id);

        // Generate JWT token
        var token = _jwtService.GenerateToken(user);

        return new AuthResponse
        {
            Token = token,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Username = user.Username,
                Role = user.Role.ToString()
            }
        };
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == request.Email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password");

        if (user.Status == UserStatus.Banned)
            throw new UnauthorizedAccessException("Account is banned");

        // Generate JWT token
        var token = _jwtService.GenerateToken(user);

        return new AuthResponse
        {
            Token = token,
            User = new UserDto
            {
                Id = user.Id,
                Email = user.Email,
                Username = user.Username,
                Role = user.Role.ToString()
            }
        };
    }

    public async Task<AuthResponse> GoogleLoginAsync(GoogleLoginRequest request)
    {
        try
        {
            // TODO: Implement proper Google ID token verification
            // For now, we'll extract email from the token payload without verification
            // In production, you should verify the token with Google
            
            if (string.IsNullOrEmpty(request.IdToken))
                throw new UnauthorizedAccessException("Invalid Google token");

            // Basic token parsing (NOT SECURE - for development only)
            // In production, use Google.Apis.Auth.GoogleJsonWebSignature.ValidateAsync()
            string? email = null;
            string? name = null;
            
            try
            {
                // This is a simplified version - you should implement proper JWT verification
                var parts = request.IdToken.Split('.');
                if (parts.Length >= 2)
                {
                    // Decode payload (basic version - not production ready)
                    var payload = parts[1];
                    // Add padding if necessary
                    while (payload.Length % 4 != 0)
                        payload += "=";
                    
                    var decoded = Convert.FromBase64String(payload);
                    var json = System.Text.Encoding.UTF8.GetString(decoded);
                    var tokenData = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                    
                    if (tokenData?.ContainsKey("email") == true)
                        email = tokenData["email"]?.ToString();
                    if (tokenData?.ContainsKey("name") == true)
                        name = tokenData["name"]?.ToString();
                }
            }
            catch
            {
                // Fallback for development - use a test email
                email = "google.user@example.com";
                name = "Google User";
            }

            if (string.IsNullOrEmpty(email))
                throw new UnauthorizedAccessException("Invalid Google token - no email found");

            // Check if user already exists
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
            {
                // Create new user from Google account
                user = new User
                {
                    Id = Guid.NewGuid(),
                    Email = email,
                    Username = name ?? email.Split('@')[0],
                    PasswordHash = string.Empty, // No password for Google auth users
                    Role = UserRole.User,
                    Status = UserStatus.Active,
                    IsFrozen = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Create wallet accounts for the new user
                await _walletService.CreateWalletAccountsForUserAsync(user.Id);
            }
            else
            {
                // Check if existing user is banned
                if (user.Status == UserStatus.Banned)
                    throw new UnauthorizedAccessException("Account is banned");
            }

            // Generate JWT token
            var token = _jwtService.GenerateToken(user);

            return new AuthResponse
            {
                Token = token,
                User = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    Username = user.Username,
                    Role = user.Role.ToString()
                }
            };
        }
        catch (Exception ex) when (ex is not UnauthorizedAccessException)
        {
            throw new InvalidOperationException("Google authentication failed: " + ex.Message);
        }
    }

    public async Task<UserProfileDto> GetUserProfileAsync(Guid userId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Id == userId);

        if (user == null)
            throw new InvalidOperationException("User not found");

        return new UserProfileDto
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            Role = user.Role.ToString(),
            Status = user.Status.ToString(),
            IsFrozen = user.IsFrozen
        };
    }
}