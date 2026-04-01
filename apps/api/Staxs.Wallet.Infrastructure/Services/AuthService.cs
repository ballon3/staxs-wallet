using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Staxs.Wallet.Application.DTOs.Auth;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Staxs.Wallet.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _context;
    private readonly IJwtService _jwtService;
    private readonly IWalletService _walletService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(AppDbContext context, IJwtService jwtService, IWalletService walletService, ILogger<AuthService> logger)
    {
        _context = context;
        _jwtService = jwtService;
        _walletService = walletService;
        _logger = logger;
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        // Normalize email to lowercase for consistency
        var normalizedEmail = request.Email.ToLowerInvariant();
        
        // Check if user already exists
        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == normalizedEmail))
            throw new InvalidOperationException("User with this email already exists");

        if (await _context.Users.AnyAsync(u => u.Username == request.Username))
            throw new InvalidOperationException("User with this username already exists");

        // Create user
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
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
        // Normalize email to lowercase for case-insensitive lookup
        var normalizedEmail = request.Email.ToLowerInvariant();
        
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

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
            _logger.LogInformation("Starting Google login process");
            
            if (string.IsNullOrEmpty(request.IdToken))
            {
                _logger.LogWarning("Google login failed: No ID token provided");
                throw new UnauthorizedAccessException("Invalid Google token");
            }

            _logger.LogInformation("Parsing Google ID token (length: {TokenLength})", request.IdToken.Length);

            // Basic token parsing (NOT SECURE - for development only)
            // In production, use Google.Apis.Auth.GoogleJsonWebSignature.ValidateAsync()
            string? email = null;
            string? name = null;
            
            try
            {
                // This is a simplified version - you should implement proper JWT verification
                var parts = request.IdToken.Split('.');
                _logger.LogInformation("Token has {PartCount} parts", parts.Length);
                
                if (parts.Length >= 2)
                {
                    // Decode payload (basic version - not production ready)
                    var payload = parts[1];
                    // Add padding if necessary
                    while (payload.Length % 4 != 0)
                        payload += "=";
                    
                    _logger.LogInformation("Decoding payload (length: {PayloadLength})", payload.Length);
                    
                    var decoded = Convert.FromBase64String(payload);
                    var json = System.Text.Encoding.UTF8.GetString(decoded);
                    _logger.LogInformation("Decoded JSON: {Json}", json);
                    
                    var tokenData = JsonSerializer.Deserialize<Dictionary<string, object>>(json);
                    
                    if (tokenData?.ContainsKey("email") == true)
                        email = tokenData["email"]?.ToString();
                    if (tokenData?.ContainsKey("name") == true)
                        name = tokenData["name"]?.ToString();
                        
                    _logger.LogInformation("Extracted email: {Email}, name: {Name}", email, name);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to parse Google token, using fallback");
                // Fallback for development - use a test email
                email = "google.user@example.com";
                name = "Google User";
            }

            if (string.IsNullOrEmpty(email))
            {
                _logger.LogError("Google login failed: No email found in token");
                throw new UnauthorizedAccessException("Invalid Google token - no email found");
            }

            // Normalize email to lowercase for consistency
            var normalizedEmail = email.ToLowerInvariant();
            _logger.LogInformation("Processing Google login for email: {Email}", normalizedEmail);

            // Check if user already exists
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == normalizedEmail);

            if (user == null)
            {
                _logger.LogInformation("Creating new user from Google account: {Email}", normalizedEmail);
                var baseUsername = !string.IsNullOrWhiteSpace(name)
                    ? name
                    : normalizedEmail.Split('@')[0];
                var uniqueUsername = await GenerateUniqueUsernameAsync(baseUsername);

                // Create new user from Google account
                user = new User
                {
                    Id = Guid.NewGuid(),
                    Email = normalizedEmail,
                    Username = uniqueUsername,
                    PasswordHash = string.Empty, // No password for Google auth users
                    Role = UserRole.User,
                    Status = UserStatus.Active,
                    IsFrozen = false,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                _logger.LogInformation("User created with ID: {UserId}", user.Id);

                // Create wallet accounts for the new user
                await _walletService.CreateWalletAccountsForUserAsync(user.Id);
                _logger.LogInformation("Wallet accounts created for user: {UserId}", user.Id);
            }
            else
            {
                _logger.LogInformation("Existing user found: {UserId}", user.Id);
                // Check if existing user is banned
                if (user.Status == UserStatus.Banned)
                {
                    _logger.LogWarning("Banned user attempted to login: {Email}", email);
                    throw new UnauthorizedAccessException("Account is banned");
                }
            }

            // Generate JWT token
            _logger.LogInformation("Generating JWT token for user: {UserId}", user.Id);
            var token = _jwtService.GenerateToken(user);
            
            _logger.LogInformation("Google login successful for user: {Email}", email);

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
            _logger.LogError(ex, "Google authentication failed with exception: {Message}", ex.Message);
            throw new InvalidOperationException("Google authentication failed: " + ex.Message);
        }
    }

    private async Task<string> GenerateUniqueUsernameAsync(string baseUsername)
    {
        const int maxLength = 50;
        var normalized = NormalizeUsername(baseUsername);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            normalized = "user";
        }

        normalized = normalized.Length > maxLength ? normalized[..maxLength] : normalized;

        var username = normalized;
        var suffix = 0;

        while (await _context.Users.AnyAsync(u => u.Username == username))
        {
            suffix++;
            var suffixText = suffix.ToString();
            var trimmedBaseLength = Math.Max(1, maxLength - suffixText.Length);
            var trimmedBase = normalized.Length > trimmedBaseLength
                ? normalized[..trimmedBaseLength]
                : normalized;
            username = $"{trimmedBase}{suffixText}";
        }

        return username;
    }

    private static string NormalizeUsername(string input)
    {
        var sanitized = Regex.Replace(input.ToLowerInvariant(), "[^a-z0-9]", string.Empty);
        return string.IsNullOrWhiteSpace(sanitized) ? "user" : sanitized;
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
