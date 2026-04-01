using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using Staxs.Wallet.Infrastructure.Services;
using Xunit;

namespace Staxs.Wallet.Tests.Services;

public class PriceServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<ICoinGeckoService> _mockCoinGeckoService;
    private readonly Mock<ILogger<PriceService>> _mockLogger;
    private readonly PriceService _priceService;

    public PriceServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
            .Options;

        _context = new AppDbContext(options);
        _mockCoinGeckoService = new Mock<ICoinGeckoService>();
        _mockLogger = new Mock<ILogger<PriceService>>();
        _priceService = new PriceService(_mockCoinGeckoService.Object, _context, _mockLogger.Object);
    }

    [Fact]
    public async Task GetPriceHistoryAsync_WithFreshCachedData_ShouldReturnCachedData()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var cachedPrices = new List<PriceHistory>
        {
            new() { Id = Guid.NewGuid(), CoinId = "bitcoin", Currency = Currency.USD, Timestamp = now.AddHours(-1), Price = 70000m },
            new() { Id = Guid.NewGuid(), CoinId = "bitcoin", Currency = Currency.USD, Timestamp = now, Price = 71000m }
        };

        _context.PriceHistories.AddRange(cachedPrices);
        await _context.SaveChangesAsync();

        // Act
        var result = await _priceService.GetPriceHistoryAsync("bitcoin", "usd", 7);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(70000m, result[0].Price);
        Assert.Equal(71000m, result[1].Price);
        
        // Verify CoinGecko was not called since we have fresh cached data
        _mockCoinGeckoService.Verify(x => x.GetPriceHistoryAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetPriceHistoryAsync_WithStaleCache_ShouldFetchFromCoinGecko()
    {
        // Arrange
        var staleTime = DateTime.UtcNow.AddHours(-5); // More than 2 hours old
        var cachedPrices = new List<PriceHistory>
        {
            new() { Id = Guid.NewGuid(), CoinId = "bitcoin", Currency = Currency.USD, Timestamp = staleTime, Price = 69000m }
        };

        _context.PriceHistories.AddRange(cachedPrices);
        await _context.SaveChangesAsync();

        var liveData = new List<PriceHistoryPoint>
        {
            new() { Timestamp = DateTime.UtcNow.AddHours(-1), Price = 70500m },
            new() { Timestamp = DateTime.UtcNow, Price = 71500m }
        };

        _mockCoinGeckoService
            .Setup(x => x.GetPriceHistoryAsync("bitcoin", "usd", 7))
            .ReturnsAsync(liveData);

        // Act
        var result = await _priceService.GetPriceHistoryAsync("bitcoin", "usd", 7);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(70500m, result[0].Price);
        Assert.Equal(71500m, result[1].Price);
        
        // Verify CoinGecko was called
        _mockCoinGeckoService.Verify(x => x.GetPriceHistoryAsync("bitcoin", "usd", 7), Times.Once);
    }

    [Fact]
    public async Task GetPriceHistoryAsync_WithNoCacheAndCoinGeckoFails_ShouldReturnEmptyList()
    {
        // Arrange
        _mockCoinGeckoService
            .Setup(x => x.GetPriceHistoryAsync("bitcoin", "usd", 7))
            .ReturnsAsync(new List<PriceHistoryPoint>());

        // Act
        var result = await _priceService.GetPriceHistoryAsync("bitcoin", "usd", 7);

        // Assert
        Assert.Empty(result);
        _mockCoinGeckoService.Verify(x => x.GetPriceHistoryAsync("bitcoin", "usd", 7), Times.Once);
    }

    [Theory]
    [InlineData("usd", Currency.USD)]
    [InlineData("eur", Currency.EUR)]
    [InlineData("USD", Currency.USD)]
    [InlineData("EUR", Currency.EUR)]
    [InlineData("invalid", Currency.USD)] // Should default to USD
    public async Task GetPriceHistoryAsync_ShouldMapCurrencyCorrectly(string inputCurrency, Currency expectedCurrency)
    {
        // Arrange
        var cachedPrices = new List<PriceHistory>
        {
            new() { Id = Guid.NewGuid(), CoinId = "bitcoin", Currency = expectedCurrency, Timestamp = DateTime.UtcNow, Price = 70000m }
        };

        _context.PriceHistories.AddRange(cachedPrices);
        await _context.SaveChangesAsync();

        // Act
        var result = await _priceService.GetPriceHistoryAsync("bitcoin", inputCurrency, 7);

        // Assert
        Assert.Single(result);
        Assert.Equal(70000m, result[0].Price);
    }

    [Fact]
    public async Task GetCurrentPricesAsync_ShouldReturnCurrentPrices()
    {
        // Arrange
        var expectedPrices = new Dictionary<string, decimal>
        {
            { "USD", 70000m },
            { "EUR", 64000m }
        };

        _mockCoinGeckoService
            .Setup(x => x.GetCurrentPricesAsync(new[] { "usd", "eur" }))
            .ReturnsAsync(expectedPrices);

        // Act
        var result = await _priceService.GetCurrentPricesAsync();

        // Assert
        Assert.Equal(70000m, result["USD"]);
        Assert.Equal(64000m, result["EUR"]);
        _mockCoinGeckoService.Verify(x => x.GetCurrentPricesAsync(new[] { "usd", "eur" }), Times.Once);
    }

    [Fact]
    public async Task CachePriceHistoryAsync_ShouldFetchAndCacheData()
    {
        // Arrange
        var priceData = new List<PriceHistoryPoint>
        {
            new() { Timestamp = DateTime.UtcNow.AddDays(-1), Price = 69000m },
            new() { Timestamp = DateTime.UtcNow, Price = 70000m }
        };

        _mockCoinGeckoService
            .Setup(x => x.GetPriceHistoryAsync("bitcoin", "usd", 30))
            .ReturnsAsync(priceData);

        // Act
        await _priceService.CachePriceHistoryAsync("bitcoin", "usd", 30);

        // Assert
        var cachedData = await _context.PriceHistories
            .Where(p => p.CoinId == "bitcoin" && p.Currency == Currency.USD)
            .ToListAsync();

        Assert.Equal(2, cachedData.Count);
        Assert.Contains(cachedData, p => p.Price == 69000m);
        Assert.Contains(cachedData, p => p.Price == 70000m);
    }

    [Fact]
    public async Task CachePriceHistoryAsync_ShouldRemoveOldData()
    {
        // Arrange
        var oldData = new PriceHistory
        {
            Id = Guid.NewGuid(),
            CoinId = "bitcoin",
            Currency = Currency.USD,
            Timestamp = DateTime.UtcNow.AddDays(-35), // Older than cutoff
            Price = 60000m
        };

        _context.PriceHistories.Add(oldData);
        await _context.SaveChangesAsync();

        var newPriceData = new List<PriceHistoryPoint>
        {
            new() { Timestamp = DateTime.UtcNow, Price = 70000m }
        };

        _mockCoinGeckoService
            .Setup(x => x.GetPriceHistoryAsync("bitcoin", "usd", 30))
            .ReturnsAsync(newPriceData);

        // Act
        await _priceService.CachePriceHistoryAsync("bitcoin", "usd", 30);

        // Assert
        var allData = await _context.PriceHistories.ToListAsync();
        Assert.Single(allData); // Old data should be removed
        Assert.Equal(70000m, allData[0].Price);
    }

    [Fact]
    public async Task CachePriceHistoryAsync_ShouldAvoidDuplicates()
    {
        // Arrange
        var existingTimestamp = DateTime.UtcNow;
        var existingData = new PriceHistory
        {
            Id = Guid.NewGuid(),
            CoinId = "bitcoin",
            Currency = Currency.USD,
            Timestamp = existingTimestamp,
            Price = 69000m
        };

        _context.PriceHistories.Add(existingData);
        await _context.SaveChangesAsync();

        var duplicateData = new List<PriceHistoryPoint>
        {
            new() { Timestamp = existingTimestamp, Price = 70000m }, // Same timestamp, different price
            new() { Timestamp = DateTime.UtcNow.AddMinutes(1), Price = 70500m }
        };

        _mockCoinGeckoService
            .Setup(x => x.GetPriceHistoryAsync("bitcoin", "usd", 7))
            .ReturnsAsync(duplicateData);

        // Act
        await _priceService.CachePriceHistoryAsync("bitcoin", "usd", 7);

        // Assert
        var allData = await _context.PriceHistories
            .Where(p => p.CoinId == "bitcoin")
            .ToListAsync();

        Assert.Equal(2, allData.Count); // Should not create duplicate
        Assert.Contains(allData, p => p.Price == 69000m); // Original data preserved
        Assert.Contains(allData, p => p.Price == 70500m); // New data added
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}