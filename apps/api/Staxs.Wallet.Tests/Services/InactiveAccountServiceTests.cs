using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using Staxs.Wallet.Infrastructure.Services;
using Xunit;

namespace Staxs.Wallet.Tests.Services;

public class InactiveAccountServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly InactiveAccountService _service;

    public InactiveAccountServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);

        var inMemoryConfig = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                {"AUTO_FREEZE_INACTIVITY_DAYS", "30"}
            })
            .Build();

        var logger = Mock.Of<ILogger<InactiveAccountService>>();
        _service = new InactiveAccountService(_context, logger, inMemoryConfig);
    }

    [Fact]
    public async Task FreezeInactiveAccounts_ShouldFreezeUsersWithNoRecentActivity()
    {
        // Arrange
        var admin = CreateUser("admin@staxs.dev", UserRole.Admin, createdAtOffsetDays: -120);
        var inactiveUser = CreateUser("inactive@example.com", UserRole.User, createdAtOffsetDays: -120);

        _context.Users.AddRange(admin, inactiveUser);
        await _context.SaveChangesAsync();

        // Act
        var frozen = await _service.FreezeInactiveAccountsAsync();

        // Assert
        frozen.Should().Be(1);
        var updatedUser = await _context.Users.FirstAsync(u => u.Id == inactiveUser.Id);
        updatedUser.IsFrozen.Should().BeTrue();
        (await _context.AdminActions.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task FreezeInactiveAccounts_ShouldSkipUsersWithRecentTransactions()
    {
        // Arrange
        var admin = CreateUser("admin@staxs.dev", UserRole.Admin, createdAtOffsetDays: -120);
        var activeUser = CreateUser("active@example.com", UserRole.User, createdAtOffsetDays: -120);

        _context.Users.AddRange(admin, activeUser);
        await _context.SaveChangesAsync();

        _context.Transactions.Add(new Transaction
        {
            Id = Guid.NewGuid(),
            Type = TransactionType.Transfer,
            Status = TransactionStatus.Completed,
            Currency = Currency.USD,
            Amount = 25,
            FromUserId = activeUser.Id,
            CreatedAt = DateTime.UtcNow.AddDays(-5)
        });

        await _context.SaveChangesAsync();

        // Act
        var frozen = await _service.FreezeInactiveAccountsAsync();

        // Assert
        frozen.Should().Be(0);
        var updatedUser = await _context.Users.FirstAsync(u => u.Id == activeUser.Id);
        updatedUser.IsFrozen.Should().BeFalse();
        (await _context.AdminActions.CountAsync()).Should().Be(0);
    }

    private static User CreateUser(string email, UserRole role, int createdAtOffsetDays)
    {
        return new User
        {
            Id = Guid.NewGuid(),
            Email = email,
            Username = email.Split('@')[0],
            PasswordHash = "hash",
            Role = role,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow.AddDays(createdAtOffsetDays),
            UpdatedAt = DateTime.UtcNow.AddDays(createdAtOffsetDays)
        };
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
