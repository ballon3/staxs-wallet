using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Staxs.Wallet.Application.DTOs.Auth;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using Staxs.Wallet.Infrastructure.Services;
using Xunit;

namespace Staxs.Wallet.Tests.Services;

public class AuthServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<IJwtService> _jwtServiceMock;
    private readonly Mock<IWalletService> _walletServiceMock;
    private readonly Mock<ILogger<AuthService>> _loggerMock;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _jwtServiceMock = new Mock<IJwtService>();
        _walletServiceMock = new Mock<IWalletService>();
        _loggerMock = new Mock<ILogger<AuthService>>();

        _authService = new AuthService(_context, _jwtServiceMock.Object, _walletServiceMock.Object, _loggerMock.Object);
    }

    [Fact]
    public async Task RegisterAsync_WithValidRequest_ShouldCreateUserAndWalletAccounts()
    {
        // Arrange
        var request = new RegisterRequest
        {
            Email = "test@example.com",
            Username = "testuser",
            Password = "TestPassword123!"
        };

        var expectedToken = "jwt-token";
        _jwtServiceMock.Setup(x => x.GenerateToken(It.IsAny<User>()))
                      .Returns(expectedToken);

        _walletServiceMock.Setup(x => x.CreateWalletAccountsForUserAsync(It.IsAny<Guid>()))
                         .Returns(Task.CompletedTask);

        // Act
        var result = await _authService.RegisterAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be(expectedToken);
        result.User.Email.Should().Be(request.Email);
        result.User.Username.Should().Be(request.Username);
        result.User.Role.Should().Be("User");

        // Verify user was created in database
        var userInDb = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == request.Email.ToLowerInvariant());
        userInDb.Should().NotBeNull();
        userInDb!.Username.Should().Be(request.Username);
        userInDb.Role.Should().Be(UserRole.User);
        userInDb.Status.Should().Be(UserStatus.Active);
        userInDb.IsFrozen.Should().BeFalse();

        // Verify password was hashed (not stored as plain text)
        userInDb.PasswordHash.Should().NotBe(request.Password);
        userInDb.PasswordHash.Should().StartWith("$2a$"); // BCrypt hash format

        // Verify wallet accounts creation was called
        _walletServiceMock.Verify(x => x.CreateWalletAccountsForUserAsync(userInDb.Id), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingEmail_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "existing@example.com",
            Username = "existing",
            PasswordHash = "hashed-password",
            Role = UserRole.User,
            Status = UserStatus.Active
        };

        _context.Users.Add(existingUser);
        await _context.SaveChangesAsync();

        var request = new RegisterRequest
        {
            Email = "existing@example.com", // Same email
            Username = "newuser",
            Password = "TestPassword123!"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _authService.RegisterAsync(request));

        exception.Message.Should().Be("User with this email already exists");

        // Verify no additional user was created
        var userCount = await _context.Users.CountAsync();
        userCount.Should().Be(1);

        // Verify wallet service was not called
        _walletServiceMock.Verify(x => x.CreateWalletAccountsForUserAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task RegisterAsync_WithExistingUsername_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var existingUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "existing@example.com",
            Username = "existinguser",
            PasswordHash = "hashed-password",
            Role = UserRole.User,
            Status = UserStatus.Active
        };

        _context.Users.Add(existingUser);
        await _context.SaveChangesAsync();

        var request = new RegisterRequest
        {
            Email = "new@example.com",
            Username = "existinguser", // Same username
            Password = "TestPassword123!"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _authService.RegisterAsync(request));

        exception.Message.Should().Be("User with this username already exists");
    }

    [Fact]
    public async Task LoginAsync_WithValidCredentials_ShouldReturnAuthResponse()
    {
        // Arrange
        var password = "TestPassword123!";
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
        
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = hashedPassword,
            Role = UserRole.User,
            Status = UserStatus.Active
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = password
        };

        var expectedToken = "jwt-token";
        _jwtServiceMock.Setup(x => x.GenerateToken(It.IsAny<User>()))
                      .Returns(expectedToken);

        // Act
        var result = await _authService.LoginAsync(request);

        // Assert
        result.Should().NotBeNull();
        result.Token.Should().Be(expectedToken);
        result.User.Id.Should().Be(user.Id);
        result.User.Email.Should().Be(user.Email);
        result.User.Username.Should().Be(user.Username);
        result.User.Role.Should().Be(user.Role.ToString());

        _jwtServiceMock.Verify(x => x.GenerateToken(It.Is<User>(u => u.Id == user.Id)), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidEmail_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "nonexistent@example.com",
            Password = "TestPassword123!"
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(request));

        exception.Message.Should().Be("Invalid email or password");

        _jwtServiceMock.Verify(x => x.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WithInvalidPassword_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        var password = "TestPassword123!";
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
        
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = hashedPassword,
            Role = UserRole.User,
            Status = UserStatus.Active
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var request = new LoginRequest
        {
            Email = "test@example.com",
            Password = "WrongPassword123!" // Wrong password
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(request));

        exception.Message.Should().Be("Invalid email or password");

        _jwtServiceMock.Verify(x => x.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_WithBannedUser_ShouldThrowUnauthorizedAccessException()
    {
        // Arrange
        var password = "TestPassword123!";
        var hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
        
        var bannedUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "banned@example.com",
            Username = "banneduser",
            PasswordHash = hashedPassword,
            Role = UserRole.User,
            Status = UserStatus.Banned // User is banned
        };

        _context.Users.Add(bannedUser);
        await _context.SaveChangesAsync();

        var request = new LoginRequest
        {
            Email = "banned@example.com",
            Password = password
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _authService.LoginAsync(request));

        exception.Message.Should().Be("Account is banned");

        _jwtServiceMock.Verify(x => x.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task GetUserProfileAsync_WithValidUserId_ShouldReturnUserProfile()
    {
        // Arrange
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = "hashed-password",
            Role = UserRole.Admin,
            Status = UserStatus.Active,
            IsFrozen = true
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Act
        var result = await _authService.GetUserProfileAsync(user.Id);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(user.Id);
        result.Email.Should().Be(user.Email);
        result.Username.Should().Be(user.Username);
        result.Role.Should().Be("Admin");
        result.Status.Should().Be("Active");
        result.IsFrozen.Should().BeTrue();
    }

    [Fact]
    public async Task GetUserProfileAsync_WithInvalidUserId_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var nonExistentUserId = Guid.NewGuid();

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _authService.GetUserProfileAsync(nonExistentUserId));

        exception.Message.Should().Be("User not found");
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

/// <summary>
/// Test cases demonstrating C#/.NET learning concepts:
/// 
/// 1. **Dependency Injection & Mocking**: 
///    - Using Moq to mock IJwtService and IWalletService
///    - Testing behavior without external dependencies
/// 
/// 2. **Entity Framework Testing**:
///    - Using In-Memory database for isolated testing
///    - Testing database operations without actual DB
/// 
/// 3. **Async/Await Testing**:
///    - All tests properly handle async operations
///    - Using Task.CompletedTask for void async mocks
/// 
/// 4. **Fluent Assertions**:
///    - More readable test assertions
///    - Better error messages for failing tests
/// 
/// 5. **Exception Testing**:
///    - Testing both success and failure scenarios
///    - Proper exception type and message verification
/// 
/// 6. **Test Isolation**:
///    - Each test uses fresh database instance
///    - Proper disposal pattern with IDisposable
/// 
/// 7. **BCrypt Integration**:
///    - Testing password hashing in integration style
///    - Verifying passwords are properly hashed
/// 
/// 8. **Business Logic Testing**:
///    - Testing user registration workflow
///    - Testing banned user access restriction
///    - Testing duplicate email/username validation
/// </summary>