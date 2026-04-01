using Microsoft.EntityFrameworkCore;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;

namespace Staxs.Wallet.Infrastructure.Services;

public interface ISeedService
{
    Task SeedDataAsync();
}

public class SeedService : ISeedService
{
    private readonly AppDbContext _context;

    public SeedService(AppDbContext context)
    {
        _context = context;
    }

    public async Task SeedDataAsync()
    {
        // Don't seed if data already exists
        if (await _context.Users.AnyAsync())
            return;

        // Create admin user
        var adminUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "admin@staxs.dev",
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = UserRole.Admin,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Create demo users
        var demoUser1 = new User
        {
            Id = Guid.NewGuid(),
            Email = "ryan@example.com",
            Username = "ryan",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Role = UserRole.User,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var demoUser2 = new User
        {
            Id = Guid.NewGuid(),
            Email = "miles@example.com",
            Username = "miles",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Role = UserRole.User,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var demoUser3 = new User
        {
            Id = Guid.NewGuid(),
            Email = "alex@example.com",
            Username = "alex",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Role = UserRole.User,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Users.AddRange(adminUser, demoUser1, demoUser2, demoUser3);
        await _context.SaveChangesAsync();

        // Create wallet accounts for all users
        var users = new[] { adminUser, demoUser1, demoUser2, demoUser3 };
        var currencies = new[] { Currency.BTC, Currency.USD, Currency.EUR };

        foreach (var user in users)
        {
            foreach (var currency in currencies)
            {
                var walletAccount = new WalletAccount
                {
                    Id = Guid.NewGuid(),
                    UserId = user.Id,
                    Currency = currency,
                    Balance = GetInitialBalance(user, currency),
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.WalletAccounts.Add(walletAccount);
            }
        }

        await _context.SaveChangesAsync();

        // Seed exchange rates
        var exchangeRates = new[]
        {
            new ExchangeRate
            {
                Id = Guid.NewGuid(),
                FromCurrency = Currency.BTC,
                ToCurrency = Currency.USD,
                Rate = 70000.0m,
                CreatedAt = DateTime.UtcNow,
                ValidUntil = DateTime.UtcNow.AddDays(1),
                IsActive = true
            },
            new ExchangeRate
            {
                Id = Guid.NewGuid(),
                FromCurrency = Currency.BTC,
                ToCurrency = Currency.EUR,
                Rate = 64500.0m,
                CreatedAt = DateTime.UtcNow,
                ValidUntil = DateTime.UtcNow.AddDays(1),
                IsActive = true
            },
            new ExchangeRate
            {
                Id = Guid.NewGuid(),
                FromCurrency = Currency.USD,
                ToCurrency = Currency.EUR,
                Rate = 0.92m,
                CreatedAt = DateTime.UtcNow,
                ValidUntil = DateTime.UtcNow.AddDays(1),
                IsActive = true
            }
        };

        _context.ExchangeRates.AddRange(exchangeRates);

        // Create sample transactions for demo users
        var sampleTransaction = new Transaction
        {
            Id = Guid.NewGuid(),
            Type = TransactionType.Transfer,
            Status = TransactionStatus.Completed,
            Currency = Currency.USD,
            Amount = 50.0m,
            Description = "Design bounty bonus",
            FromUserId = demoUser2.Id, // miles
            ToUserId = demoUser1.Id,   // ryan
            CreatedAt = DateTime.UtcNow.AddHours(-2),
            UpdatedAt = DateTime.UtcNow.AddHours(-2)
        };

        _context.Transactions.Add(sampleTransaction);

        await _context.SaveChangesAsync();
    }

    private static decimal GetInitialBalance(User user, Currency currency)
    {
        // Give admin more balance for testing
        if (user.Role == UserRole.Admin)
        {
            return currency switch
            {
                Currency.BTC => 1.0m,
                Currency.USD => 100000.0m,
                Currency.EUR => 50000.0m,
                _ => 0m
            };
        }

        // Demo users get some initial balance
        return currency switch
        {
            Currency.BTC => 0.015m,
            Currency.USD => 1240.0m,
            Currency.EUR => 320.0m,
            _ => 0m
        };
    }
}