using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Staxs.Wallet.Application.DTOs.Admin;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using Staxs.Wallet.Infrastructure.Services;
using Xunit;

namespace Staxs.Wallet.Tests.Services;

public class AdminServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<ILogger<AdminService>> _loggerMock;
    private readonly AdminService _adminService;
    private readonly User _adminUser;
    private readonly User _regularUser;
    private readonly User _otherAdminUser;

    public AdminServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _loggerMock = new Mock<ILogger<AdminService>>();
        _adminService = new AdminService(_context, _loggerMock.Object);

        // Setup test users
        _adminUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin",
            Email = "admin@test.com",
            PasswordHash = "test-hash",
            Role = UserRole.Admin,
            Status = UserStatus.Active,
            IsFrozen = false,
            CreatedAt = DateTime.UtcNow
        };

        _regularUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "regular",
            Email = "user@test.com",
            PasswordHash = "test-hash",
            Role = UserRole.User,
            Status = UserStatus.Active,
            IsFrozen = false,
            CreatedAt = DateTime.UtcNow
        };

        _otherAdminUser = new User
        {
            Id = Guid.NewGuid(),
            Username = "admin2",
            Email = "admin2@test.com",
            PasswordHash = "test-hash",
            Role = UserRole.Admin,
            Status = UserStatus.Active,
            IsFrozen = false,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.AddRange(_adminUser, _regularUser, _otherAdminUser);
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    #region GetAllUsersAsync Tests

    [Fact]
    public async Task GetAllUsersAsync_WithAdminUser_ShouldReturnAllUsers()
    {
        // Act
        var result = await _adminService.GetAllUsersAsync(_adminUser.Id);

        // Assert
        result.Should().NotBeNull();
        result.Should().HaveCount(3);
        result.Should().Contain(u => u.Username == "admin");
        result.Should().Contain(u => u.Username == "regular");
        result.Should().Contain(u => u.Username == "admin2");
    }

    [Fact]
    public async Task GetAllUsersAsync_WithRegularUser_ShouldThrowUnauthorizedException()
    {
        // Act & Assert
        var act = () => _adminService.GetAllUsersAsync(_regularUser.Id);
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
                 .WithMessage("Only administrators can view all users");
    }

    [Fact]
    public async Task GetAllUsersAsync_WithNonExistentUser_ShouldThrowUnauthorizedException()
    {
        // Act & Assert
        var act = () => _adminService.GetAllUsersAsync(Guid.NewGuid());
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
                 .WithMessage("Only administrators can view all users");
    }

    #endregion

    #region TopUpUserAccountAsync Tests

    [Fact]
    public async Task TopUpUserAccountAsync_WithValidRequest_ShouldCreditAccount()
    {
        // Arrange
        var walletAccount = new WalletAccount
        {
            Id = Guid.NewGuid(),
            UserId = _regularUser.Id,
            Currency = Currency.USD,
            Balance = 100.00m,
            CreatedAt = DateTime.UtcNow
        };
        _context.WalletAccounts.Add(walletAccount);
        await _context.SaveChangesAsync();

        var request = new TopUpRequest
        {
            UserId = _regularUser.Id,
            Currency = "USD",
            Amount = 50.00m,
            Description = "Test top-up"
        };

        // Act
        var result = await _adminService.TopUpUserAccountAsync(_adminUser.Id, request);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.NewBalance.Should().Be(150.00m);
        result.TransactionId.Should().NotBe(Guid.Empty);

        // Verify database changes
        var updatedAccount = await _context.WalletAccounts.FirstAsync(wa => wa.Id == walletAccount.Id);
        updatedAccount.Balance.Should().Be(150.00m);

        var transaction = await _context.Transactions.FirstAsync(t => t.Id == result.TransactionId);
        transaction.Type.Should().Be(TransactionType.Topup);
        transaction.Amount.Should().Be(50.00m);
        transaction.Currency.Should().Be(Currency.USD);

        var adminAction = await _context.AdminActions.FirstAsync(aa => aa.AdminUserId == _adminUser.Id);
        adminAction.Type.Should().Be(AdminActionType.Topup);
        adminAction.TargetUserId.Should().Be(_regularUser.Id);
    }

    [Fact]
    public async Task TopUpUserAccountAsync_WithInvalidCurrency_ShouldThrowArgumentException()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = _regularUser.Id,
            Currency = "INVALID",
            Amount = 50.00m
        };

        // Act & Assert
        var act = () => _adminService.TopUpUserAccountAsync(_adminUser.Id, request);
        await act.Should().ThrowAsync<ArgumentException>()
                 .WithMessage("Invalid currency: INVALID");
    }

    [Fact]
    public async Task TopUpUserAccountAsync_WithZeroAmount_ShouldThrowArgumentException()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = _regularUser.Id,
            Currency = "USD",
            Amount = 0
        };

        // Act & Assert
        var act = () => _adminService.TopUpUserAccountAsync(_adminUser.Id, request);
        await act.Should().ThrowAsync<ArgumentException>()
                 .WithMessage("Top-up amount must be greater than zero");
    }

    [Fact]
    public async Task TopUpUserAccountAsync_WithNonAdminUser_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = _adminUser.Id,
            Currency = "USD",
            Amount = 50.00m
        };

        // Act & Assert
        var act = () => _adminService.TopUpUserAccountAsync(_regularUser.Id, request);
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
                 .WithMessage("Only administrators can perform top-up operations");
    }

    [Fact]
    public async Task TopUpUserAccountAsync_WithNonExistentUser_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = Guid.NewGuid(),
            Currency = "USD",
            Amount = 50.00m
        };

        // Act & Assert
        var act = () => _adminService.TopUpUserAccountAsync(_adminUser.Id, request);
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Target user not found");
    }

    [Fact]
    public async Task TopUpUserAccountAsync_WithNonExistentWalletAccount_ShouldThrowInvalidOperationException()
    {
        // Arrange
        var request = new TopUpRequest
        {
            UserId = _regularUser.Id,
            Currency = "BTC", // No BTC wallet account exists
            Amount = 0.01m
        };

        // Act & Assert
        var act = () => _adminService.TopUpUserAccountAsync(_adminUser.Id, request);
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Target user does not have a BTC account");
    }

    #endregion

    #region BanUserAsync Tests

    [Fact]
    public async Task BanUserAsync_WithValidUser_ShouldBanUser()
    {
        // Act
        var result = await _adminService.BanUserAsync(_adminUser.Id, _regularUser.Id);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Message.Should().Be($"User {_regularUser.Username} has been banned successfully");

        // Verify database changes
        var updatedUser = await _context.Users.FirstAsync(u => u.Id == _regularUser.Id);
        updatedUser.Status.Should().Be(UserStatus.Banned);

        var adminAction = await _context.AdminActions.FirstAsync(aa => aa.AdminUserId == _adminUser.Id && aa.Type == AdminActionType.UserBan);
        adminAction.TargetUserId.Should().Be(_regularUser.Id);
    }

    [Fact]
    public async Task BanUserAsync_WithAlreadyBannedUser_ShouldReturnFailure()
    {
        // Arrange
        _regularUser.Status = UserStatus.Banned;
        await _context.SaveChangesAsync();

        // Act
        var result = await _adminService.BanUserAsync(_adminUser.Id, _regularUser.Id);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Be("User is already banned");
    }

    [Fact]
    public async Task BanUserAsync_TryingToBanAnotherAdmin_ShouldThrowInvalidOperationException()
    {
        // Act & Assert
        var act = () => _adminService.BanUserAsync(_adminUser.Id, _otherAdminUser.Id);
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Cannot ban another administrator");
    }

    [Fact]
    public async Task BanUserAsync_WithNonAdminUser_ShouldThrowUnauthorizedException()
    {
        // Act & Assert
        var act = () => _adminService.BanUserAsync(_regularUser.Id, _otherAdminUser.Id);
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
                 .WithMessage("Only administrators can ban users");
    }

    [Fact]
    public async Task BanUserAsync_WithNonExistentUser_ShouldThrowInvalidOperationException()
    {
        // Act & Assert
        var act = () => _adminService.BanUserAsync(_adminUser.Id, Guid.NewGuid());
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Target user not found");
    }

    #endregion

    #region UnbanUserAsync Tests

    [Fact]
    public async Task UnbanUserAsync_WithBannedUser_ShouldUnbanUser()
    {
        // Arrange
        _regularUser.Status = UserStatus.Banned;
        await _context.SaveChangesAsync();

        // Act
        var result = await _adminService.UnbanUserAsync(_adminUser.Id, _regularUser.Id);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Message.Should().Be($"User {_regularUser.Username} has been unbanned successfully");

        // Verify database changes
        var updatedUser = await _context.Users.FirstAsync(u => u.Id == _regularUser.Id);
        updatedUser.Status.Should().Be(UserStatus.Active);

        var adminAction = await _context.AdminActions.FirstAsync(aa => aa.AdminUserId == _adminUser.Id && aa.Type == AdminActionType.UserUnban);
        adminAction.TargetUserId.Should().Be(_regularUser.Id);
    }

    [Fact]
    public async Task UnbanUserAsync_WithNotBannedUser_ShouldReturnFailure()
    {
        // Act
        var result = await _adminService.UnbanUserAsync(_adminUser.Id, _regularUser.Id);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Be("User is not currently banned");
    }

    [Fact]
    public async Task UnbanUserAsync_WithNonAdminUser_ShouldThrowUnauthorizedException()
    {
        // Act & Assert
        var act = () => _adminService.UnbanUserAsync(_regularUser.Id, _otherAdminUser.Id);
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
                 .WithMessage("Only administrators can unban users");
    }

    [Fact]
    public async Task UnbanUserAsync_WithNonExistentUser_ShouldThrowInvalidOperationException()
    {
        // Act & Assert
        var act = () => _adminService.UnbanUserAsync(_adminUser.Id, Guid.NewGuid());
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Target user not found");
    }

    #endregion

    #region FreezeUserAsync Tests

    [Fact]
    public async Task FreezeUserAsync_WithValidUser_ShouldFreezeUser()
    {
        // Act
        var result = await _adminService.FreezeUserAsync(_adminUser.Id, _regularUser.Id);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Message.Should().Be($"User {_regularUser.Username} has been frozen successfully");

        // Verify database changes
        var updatedUser = await _context.Users.FirstAsync(u => u.Id == _regularUser.Id);
        updatedUser.IsFrozen.Should().BeTrue();

        var adminAction = await _context.AdminActions.FirstAsync(aa => aa.AdminUserId == _adminUser.Id && aa.Type == AdminActionType.UserFreeze);
        adminAction.TargetUserId.Should().Be(_regularUser.Id);
    }

    [Fact]
    public async Task FreezeUserAsync_WithAlreadyFrozenUser_ShouldReturnFailure()
    {
        // Arrange
        _regularUser.IsFrozen = true;
        await _context.SaveChangesAsync();

        // Act
        var result = await _adminService.FreezeUserAsync(_adminUser.Id, _regularUser.Id);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Be("User is already frozen");
    }

    [Fact]
    public async Task FreezeUserAsync_TryingToFreezeAnotherAdmin_ShouldThrowInvalidOperationException()
    {
        // Act & Assert
        var act = () => _adminService.FreezeUserAsync(_adminUser.Id, _otherAdminUser.Id);
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Cannot freeze another administrator");
    }

    [Fact]
    public async Task FreezeUserAsync_WithNonAdminUser_ShouldThrowUnauthorizedException()
    {
        // Act & Assert
        var act = () => _adminService.FreezeUserAsync(_regularUser.Id, _otherAdminUser.Id);
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
                 .WithMessage("Only administrators can freeze users");
    }

    [Fact]
    public async Task FreezeUserAsync_WithNonExistentUser_ShouldThrowInvalidOperationException()
    {
        // Act & Assert
        var act = () => _adminService.FreezeUserAsync(_adminUser.Id, Guid.NewGuid());
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Target user not found");
    }

    #endregion

    #region UnfreezeUserAsync Tests

    [Fact]
    public async Task UnfreezeUserAsync_WithFrozenUser_ShouldUnfreezeUser()
    {
        // Arrange
        _regularUser.IsFrozen = true;
        await _context.SaveChangesAsync();

        // Act
        var result = await _adminService.UnfreezeUserAsync(_adminUser.Id, _regularUser.Id);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Message.Should().Be($"User {_regularUser.Username} has been unfrozen successfully");

        // Verify database changes
        var updatedUser = await _context.Users.FirstAsync(u => u.Id == _regularUser.Id);
        updatedUser.IsFrozen.Should().BeFalse();

        var adminAction = await _context.AdminActions.FirstAsync(aa => aa.AdminUserId == _adminUser.Id && aa.Type == AdminActionType.UserUnfreeze);
        adminAction.TargetUserId.Should().Be(_regularUser.Id);
    }

    [Fact]
    public async Task UnfreezeUserAsync_WithNotFrozenUser_ShouldReturnFailure()
    {
        // Act
        var result = await _adminService.UnfreezeUserAsync(_adminUser.Id, _regularUser.Id);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Be("User is not currently frozen");
    }

    [Fact]
    public async Task UnfreezeUserAsync_WithNonAdminUser_ShouldThrowUnauthorizedException()
    {
        // Act & Assert
        var act = () => _adminService.UnfreezeUserAsync(_regularUser.Id, _otherAdminUser.Id);
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
                 .WithMessage("Only administrators can unfreeze users");
    }

    [Fact]
    public async Task UnfreezeUserAsync_WithNonExistentUser_ShouldThrowInvalidOperationException()
    {
        // Act & Assert
        var act = () => _adminService.UnfreezeUserAsync(_adminUser.Id, Guid.NewGuid());
        await act.Should().ThrowAsync<InvalidOperationException>()
                 .WithMessage("Target user not found");
    }

    #endregion
}