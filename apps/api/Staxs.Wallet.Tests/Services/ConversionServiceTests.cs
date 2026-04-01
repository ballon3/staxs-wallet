using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Staxs.Wallet.Application.DTOs.Conversion;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using Staxs.Wallet.Infrastructure.Services;
using Xunit;

namespace Staxs.Wallet.Tests.Services;

public class ConversionServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly ConversionService _conversionService;
    private readonly Mock<ICoinGeckoService> _coinGeckoServiceMock;
    private readonly Mock<ILogger<ConversionService>> _loggerMock;
    private readonly User _testUser;
    private readonly WalletAccount _usdAccount;
    private readonly WalletAccount _btcAccount;
    private readonly WalletAccount _eurAccount;

    public ConversionServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AppDbContext(options);
        _coinGeckoServiceMock = new Mock<ICoinGeckoService>();
        _loggerMock = new Mock<ILogger<ConversionService>>();
        _conversionService = new ConversionService(_context, _coinGeckoServiceMock.Object, _loggerMock.Object);

        // Create test user
        _testUser = new User
        {
            Id = Guid.NewGuid(),
            Email = "test@example.com",
            Username = "testuser",
            PasswordHash = "hashedpassword",
            Role = UserRole.User,
            Status = UserStatus.Active
        };

        // Create wallet accounts
        _usdAccount = new WalletAccount
        {
            Id = Guid.NewGuid(),
            UserId = _testUser.Id,
            Currency = Currency.USD,
            Balance = 1000m
        };

        _btcAccount = new WalletAccount
        {
            Id = Guid.NewGuid(),
            UserId = _testUser.Id,
            Currency = Currency.BTC,
            Balance = 0.1m
        };

        _eurAccount = new WalletAccount
        {
            Id = Guid.NewGuid(),
            UserId = _testUser.Id,
            Currency = Currency.EUR,
            Balance = 800m
        };

        // Create exchange rates
        var exchangeRates = new[]
        {
            new ExchangeRate
            {
                Id = Guid.NewGuid(),
                FromCurrency = Currency.USD,
                ToCurrency = Currency.BTC,
                Rate = 0.000014m, // 1 USD = 0.000014 BTC (roughly $71,429 per BTC)
                IsActive = true,
                ValidUntil = DateTime.UtcNow.AddDays(1)
            },
            new ExchangeRate
            {
                Id = Guid.NewGuid(),
                FromCurrency = Currency.USD,
                ToCurrency = Currency.EUR,
                Rate = 0.92m, // 1 USD = 0.92 EUR
                IsActive = true,
                ValidUntil = DateTime.UtcNow.AddDays(1)
            }
        };

        _context.Users.Add(_testUser);
        _context.WalletAccounts.AddRange(_usdAccount, _btcAccount, _eurAccount);
        _context.ExchangeRates.AddRange(exchangeRates);
        _context.SaveChanges();

        // Setup CoinGecko mock to return empty results so it falls back to database
        _coinGeckoServiceMock.Setup(x => x.GetExchangeRatesAsync())
            .ReturnsAsync(new Dictionary<string, decimal>());
    }

    [Fact]
    public async Task ConvertCurrencyAsync_ValidUsdToBtcConversion_ShouldSucceed()
    {
        // Arrange
        var request = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "BTC",
            Amount = 100m
        };

        // Act
        var result = await _conversionService.ConvertCurrencyAsync(_testUser.Id, request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(100m, result.FromAmount);
        Assert.Equal(0.000014m, result.Rate);
        Assert.Equal(0.00140000m, result.ToAmount); // 100 * 0.000014, rounded to 8 decimals

        // Verify account balances were updated
        var updatedUsdAccount = await _context.WalletAccounts.FindAsync(_usdAccount.Id);
        var updatedBtcAccount = await _context.WalletAccounts.FindAsync(_btcAccount.Id);

        Assert.Equal(900m, updatedUsdAccount!.Balance); // 1000 - 100
        Assert.Equal(0.10140000m, updatedBtcAccount!.Balance); // 0.1 + 0.00140000

        // Verify transactions were created
        var transactions = await _context.Transactions
            .Where(t => t.ReferenceGroupId == result.ReferenceGroupId)
            .ToListAsync();

        Assert.Equal(2, transactions.Count);
        Assert.All(transactions, t => Assert.Equal(TransactionType.Conversion, t.Type));
        Assert.All(transactions, t => Assert.Equal(TransactionStatus.Completed, t.Status));
    }

    [Fact]
    public async Task ConvertCurrencyAsync_ValidUsdToEurConversion_ShouldSucceed()
    {
        // Arrange
        var request = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "EUR",
            Amount = 100m
        };

        // Act
        var result = await _conversionService.ConvertCurrencyAsync(_testUser.Id, request);

        // Assert
        Assert.True(result.Success);
        Assert.Equal(100m, result.FromAmount);
        Assert.Equal(0.92m, result.Rate);
        Assert.Equal(92.00m, result.ToAmount);

        // Verify account balances
        var updatedUsdAccount = await _context.WalletAccounts.FindAsync(_usdAccount.Id);
        var updatedEurAccount = await _context.WalletAccounts.FindAsync(_eurAccount.Id);

        Assert.Equal(900m, updatedUsdAccount!.Balance);
        Assert.Equal(892.00m, updatedEurAccount!.Balance); // 800 + 92
    }

    [Fact]
    public async Task ConvertCurrencyAsync_InsufficientFunds_ShouldThrowException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "BTC",
            Amount = 2000m // More than the user has (1000)
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _conversionService.ConvertCurrencyAsync(_testUser.Id, request));

        Assert.Contains("Insufficient USD balance", exception.Message);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_SameCurrency_ShouldThrowException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "USD",
            Amount = 100m
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _conversionService.ConvertCurrencyAsync(_testUser.Id, request));

        Assert.Contains("From and To currencies must be different", exception.Message);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_InvalidCurrency_ShouldThrowException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            FromCurrency = "INVALID",
            ToCurrency = "USD",
            Amount = 100m
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _conversionService.ConvertCurrencyAsync(_testUser.Id, request));

        Assert.Contains("Invalid from currency", exception.Message);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_InactiveUser_ShouldThrowException()
    {
        // Arrange
        _testUser.Status = UserStatus.Banned;
        await _context.SaveChangesAsync();

        var request = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "BTC",
            Amount = 100m
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => _conversionService.ConvertCurrencyAsync(_testUser.Id, request));

        Assert.Contains("User not found or inactive", exception.Message);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_MissingFromAccount_ShouldThrowException()
    {
        // Arrange
        // Remove USD account
        _context.WalletAccounts.Remove(_usdAccount);
        await _context.SaveChangesAsync();

        var request = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "BTC",
            Amount = 100m
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _conversionService.ConvertCurrencyAsync(_testUser.Id, request));

        Assert.Contains("User does not have a USD account", exception.Message);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_MissingToAccount_ShouldThrowException()
    {
        // Arrange
        // Remove BTC account
        _context.WalletAccounts.Remove(_btcAccount);
        await _context.SaveChangesAsync();

        var request = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "BTC",
            Amount = 100m
        };

        // Act & Assert
        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _conversionService.ConvertCurrencyAsync(_testUser.Id, request));

        Assert.Contains("User does not have a BTC account", exception.Message);
    }

    [Fact]
    public async Task GetExchangeRateAsync_DirectRate_ShouldReturnRate()
    {
        // Act
        var rate = await _conversionService.GetExchangeRateAsync("USD", "BTC");

        // Assert
        Assert.Equal(0.000014m, rate);
    }

    [Fact]
    public async Task GetExchangeRateAsync_ReverseRate_ShouldReturnInverse()
    {
        // Act
        var rate = await _conversionService.GetExchangeRateAsync("BTC", "USD");

        // Assert
        Assert.Equal(1 / 0.000014m, rate); // Should calculate inverse
    }

    [Fact]
    public async Task GetExchangeRateAsync_NonExistentRate_ShouldThrowException()
    {
        // Act & Assert - Test with a currency that doesn't exist in exchange rates
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _conversionService.GetExchangeRateAsync("INVALID", "USD"));

        Assert.Contains("Invalid from currency", exception.Message);
    }

    [Fact]
    public async Task ConvertCurrencyAsync_BtcPrecision_ShouldRoundTo8Decimals()
    {
        // Arrange
        var request = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "BTC",
            Amount = 123.456789m // This will result in many decimal places
        };

        // Act
        var result = await _conversionService.ConvertCurrencyAsync(_testUser.Id, request);

        // Assert
        // 123.456789 * 0.000014 = 0.001728395046, should round to 0.00172840 (8 decimal places)
        Assert.Equal(0.00172840m, result.ToAmount);
        
        // Verify the BTC balance was updated with proper precision
        var updatedBtcAccount = await _context.WalletAccounts.FindAsync(_btcAccount.Id);
        Assert.Equal(0.10172840m, updatedBtcAccount!.Balance);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}