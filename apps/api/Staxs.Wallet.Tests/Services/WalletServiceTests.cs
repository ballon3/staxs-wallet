using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using Staxs.Wallet.Infrastructure.Services;
using Xunit;

namespace Staxs.Wallet.Tests.Services;

public class WalletServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly WalletService _walletService;

    public WalletServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _walletService = new WalletService(_context);
    }

    [Fact]
    public async Task CreateWalletAccountsForUserAsync_ShouldCreateAllThreeCurrencyAccounts()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        await _walletService.CreateWalletAccountsForUserAsync(userId);

        // Assert
        var walletAccounts = await _context.WalletAccounts
            .Where(wa => wa.UserId == userId)
            .ToListAsync();

        walletAccounts.Should().HaveCount(3);

        // Verify all currencies are created
        walletAccounts.Should().Contain(wa => wa.Currency == Currency.BTC);
        walletAccounts.Should().Contain(wa => wa.Currency == Currency.USD);
        walletAccounts.Should().Contain(wa => wa.Currency == Currency.EUR);

        // Verify all balances start at zero
        walletAccounts.Should().OnlyContain(wa => wa.Balance == 0m);

        // Verify all accounts belong to the user
        walletAccounts.Should().OnlyContain(wa => wa.UserId == userId);

        // Verify all accounts have valid IDs and timestamps
        walletAccounts.Should().OnlyContain(wa => wa.Id != Guid.Empty);
        walletAccounts.Should().OnlyContain(wa => wa.CreatedAt > DateTime.MinValue);
        walletAccounts.Should().OnlyContain(wa => wa.UpdatedAt > DateTime.MinValue);
    }

    [Fact]
    public async Task CreateWalletAccountsForUserAsync_ShouldCreateUniqueAccountIds()
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        await _walletService.CreateWalletAccountsForUserAsync(userId);

        // Assert
        var walletAccounts = await _context.WalletAccounts
            .Where(wa => wa.UserId == userId)
            .ToListAsync();

        var accountIds = walletAccounts.Select(wa => wa.Id).ToList();
        accountIds.Should().OnlyHaveUniqueItems("each wallet account should have a unique ID");
    }

    [Fact]
    public async Task CreateWalletAccountsForUserAsync_ForMultipleUsers_ShouldCreateSeparateAccounts()
    {
        // Arrange
        var userId1 = Guid.NewGuid();
        var userId2 = Guid.NewGuid();

        // Act
        await _walletService.CreateWalletAccountsForUserAsync(userId1);
        await _walletService.CreateWalletAccountsForUserAsync(userId2);

        // Assert
        var user1Accounts = await _context.WalletAccounts
            .Where(wa => wa.UserId == userId1)
            .ToListAsync();

        var user2Accounts = await _context.WalletAccounts
            .Where(wa => wa.UserId == userId2)
            .ToListAsync();

        user1Accounts.Should().HaveCount(3);
        user2Accounts.Should().HaveCount(3);

        // Verify no account IDs are shared between users
        var user1AccountIds = user1Accounts.Select(wa => wa.Id);
        var user2AccountIds = user2Accounts.Select(wa => wa.Id);
        user1AccountIds.Should().NotIntersectWith(user2AccountIds);
    }

    [Fact]
    public async Task GetUserWalletAccountsAsync_WithValidUserId_ShouldReturnUserAccounts()
    {
        // Arrange
        var userId = Guid.NewGuid();
        var otherUserId = Guid.NewGuid();

        // Create accounts for target user
        await _walletService.CreateWalletAccountsForUserAsync(userId);
        // Create accounts for other user (should not be returned)
        await _walletService.CreateWalletAccountsForUserAsync(otherUserId);

        // Act
        var result = await _walletService.GetUserWalletAccountsAsync(userId);

        // Assert
        result.Should().HaveCount(3);
        result.Should().OnlyContain(wa => wa.UserId == userId);

        // Verify accounts are ordered by currency (BTC, EUR, USD alphabetically)
        var currencies = result.Select(wa => wa.Currency).ToList();
        currencies.Should().BeInAscendingOrder();
    }

    [Fact]
    public async Task GetUserWalletAccountsAsync_WithNonExistentUserId_ShouldReturnEmptyList()
    {
        // Arrange
        var nonExistentUserId = Guid.NewGuid();

        // Act
        var result = await _walletService.GetUserWalletAccountsAsync(nonExistentUserId);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task GetUserWalletAccountsAsync_ShouldIncludeBalanceUpdates()
    {
        // Arrange
        var userId = Guid.NewGuid();
        await _walletService.CreateWalletAccountsForUserAsync(userId);

        // Manually update one account balance to test retrieval
        var btcAccount = await _context.WalletAccounts
            .FirstAsync(wa => wa.UserId == userId && wa.Currency == Currency.BTC);
        btcAccount.Balance = 1.5m;
        btcAccount.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();

        // Act
        var result = await _walletService.GetUserWalletAccountsAsync(userId);

        // Assert
        var btcAccountResult = result.First(wa => wa.Currency == Currency.BTC);
        btcAccountResult.Balance.Should().Be(1.5m);

        var otherAccounts = result.Where(wa => wa.Currency != Currency.BTC);
        otherAccounts.Should().OnlyContain(wa => wa.Balance == 0m);
    }

    [Theory]
    [InlineData(Currency.BTC)]
    [InlineData(Currency.USD)]
    [InlineData(Currency.EUR)]
    public async Task CreateWalletAccountsForUserAsync_ShouldCreateAccountForEachCurrency(Currency expectedCurrency)
    {
        // Arrange
        var userId = Guid.NewGuid();

        // Act
        await _walletService.CreateWalletAccountsForUserAsync(userId);

        // Assert
        var account = await _context.WalletAccounts
            .FirstOrDefaultAsync(wa => wa.UserId == userId && wa.Currency == expectedCurrency);

        account.Should().NotBeNull($"account for {expectedCurrency} should exist");
        account!.UserId.Should().Be(userId);
        account.Currency.Should().Be(expectedCurrency);
        account.Balance.Should().Be(0m);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

/// <summary>
/// Test cases demonstrating C#/.NET learning concepts:
/// 
/// 1. **Theory-based Testing**:
///    - Using [Theory] and [InlineData] to test multiple scenarios
///    - Parameterized tests for different currencies
/// 
/// 2. **LINQ Testing**:
///    - Using LINQ operations (Where, Select, First, etc.)
///    - Testing collection operations and filtering
/// 
/// 3. **Entity Framework Queries**:
///    - Testing database queries and relationships
///    - Using async EF operations properly
/// 
/// 4. **Collection Assertions**:
///    - Testing collection properties (count, uniqueness, ordering)
///    - Using FluentAssertions collection methods
/// 
/// 5. **Enum Testing**:
///    - Working with enum values in tests
///    - Testing enum-based logic
/// 
/// 6. **DateTime Handling**:
///    - Testing timestamp creation and updates
///    - Comparing DateTime values in assertions
/// 
/// 7. **Database State Management**:
///    - Testing data persistence and retrieval
///    - Manual database updates for testing scenarios
/// 
/// 8. **Edge Case Testing**:
///    - Testing with non-existent data
///    - Testing data isolation between users
/// </summary>