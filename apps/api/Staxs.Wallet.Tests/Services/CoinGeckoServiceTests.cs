using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using Staxs.Wallet.Infrastructure.Services;
using System.Net;
using System.Text.Json;
using Xunit;

namespace Staxs.Wallet.Tests.Services;

public class CoinGeckoServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly HttpClient _httpClient;
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly Mock<ILogger<CoinGeckoService>> _mockLogger;
    private readonly CoinGeckoService _coinGeckoService;

    public CoinGeckoServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: $"TestDb_{Guid.NewGuid()}")
            .Options;

        _context = new AppDbContext(options);
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();
        _httpClient = new HttpClient(_mockHttpMessageHandler.Object);
        _mockConfiguration = new Mock<IConfiguration>();
        _mockLogger = new Mock<ILogger<CoinGeckoService>>();
        
        _coinGeckoService = new CoinGeckoService(_httpClient, _context, _mockConfiguration.Object, _mockLogger.Object);
    }

    [Fact]
    public async Task GetCurrentPricesAsync_WithApiFailure_ShouldReturnFallbackPrices()
    {
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.Forbidden)); // API failure

        // Act
        var result = await _coinGeckoService.GetCurrentPricesAsync(new[] { "usd", "eur" });

        // Assert
        Assert.Equal(70000m, result["USD"]); // Fallback USD price
        Assert.Equal(64400m, result["EUR"]); // Fallback EUR price (70000 * 0.92)
    }

    [Fact]
    public async Task GetCurrentPricesAsync_WithSuccessfulApi_ShouldReturnApiPrices()
    {
        // Arrange
        var apiResponse = new
        {
            bitcoin = new
            {
                usd = 72000.0,
                eur = 66000.0
            }
        };

        var jsonResponse = JsonSerializer.Serialize(apiResponse);
        
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse)
            });

        // Act
        var result = await _coinGeckoService.GetCurrentPricesAsync(new[] { "usd", "eur" });

        // Assert
        Assert.Equal(72000m, result["USD"]);
        Assert.Equal(66000m, result["EUR"]);
    }

    [Fact]
    public async Task GetPriceHistoryAsync_WithApiFailure_ShouldReturnFallbackData()
    {
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.TooManyRequests)); // API failure

        // Act
        var result = await _coinGeckoService.GetPriceHistoryAsync("bitcoin", "usd", 7);

        // Assert
        Assert.Equal(8, result.Count); // 7 days + today = 8 data points
        Assert.All(result, point => Assert.True(point.Price > 0));
        Assert.All(result, point => Assert.True(point.Price is >= 66500m and <= 73500m)); // Within 5% of base price
    }

    [Fact]
    public async Task GetPriceHistoryAsync_WithEurCurrency_ShouldReturnEurFallbackData()
    {
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.InternalServerError)); // API failure

        // Act
        var result = await _coinGeckoService.GetPriceHistoryAsync("bitcoin", "eur", 30);

        // Assert
        Assert.Equal(31, result.Count); // 30 days + today = 31 data points
        Assert.All(result, point => Assert.True(point.Price > 0));
        Assert.All(result, point => Assert.True(point.Price is >= 61275m and <= 67725m)); // EUR range (64500 ± 5%)
    }

    [Fact]
    public async Task GetPriceHistoryAsync_WithSuccessfulApi_ShouldParseCorrectly()
    {
        // Arrange
        var apiResponse = new
        {
            prices = new decimal[][]
            {
                new decimal[] { 1640995200000, 47000.5m }, // Timestamp in milliseconds, price
                new decimal[] { 1641081600000, 47500.75m }
            }
        };

        var jsonResponse = JsonSerializer.Serialize(apiResponse);
        
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse)
            });

        // Act
        var result = await _coinGeckoService.GetPriceHistoryAsync("bitcoin", "usd", 2);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(47000.5m, result[0].Price);
        Assert.Equal(47500.75m, result[1].Price);
    }

    [Theory]
    [InlineData("usd", 70000)]
    [InlineData("eur", 64400)]
    public void GetFallbackCurrentPrices_ShouldReturnCorrectPrices(string currency, decimal expectedPrice)
    {
        // This tests the private fallback method indirectly through API failure
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new HttpRequestException("Network error"));

        // Act
        var result = _coinGeckoService.GetCurrentPricesAsync(new[] { currency }).Result;

        // Assert
        Assert.Equal(expectedPrice, result[currency.ToUpper()]);
    }

    [Fact]
    public async Task GetPriceHistoryAsync_FallbackData_ShouldHaveRealisticVariation()
    {
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ThrowsAsync(new Exception("API unavailable"));

        // Act
        var result = await _coinGeckoService.GetPriceHistoryAsync("bitcoin", "usd", 30);

        // Assert
        Assert.Equal(31, result.Count);
        
        // Check that prices vary (not all the same)
        var prices = result.Select(r => r.Price).ToList();
        Assert.True(prices.Min() != prices.Max(), "Fallback prices should have variation");
        
        // Check timestamps are in correct order
        var timestamps = result.Select(r => r.Timestamp).ToList();
        Assert.Equal(timestamps.OrderBy(t => t).ToList(), timestamps);
        
        // Check variation is reasonable (within ±5% of base price)
        var basePrice = 70000m;
        Assert.All(prices, price => Assert.True(price >= basePrice * 0.95m && price <= basePrice * 1.05m));
    }

    [Fact]
    public async Task GetExchangeRatesAsync_WithApiFailure_ShouldHandleGracefully()
    {
        // Arrange
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.Unauthorized));

        // Act
        var result = await _coinGeckoService.GetExchangeRatesAsync();

        // Assert
        Assert.Empty(result); // Should return empty dictionary on failure
    }

    [Fact]
    public async Task UpdateExchangeRatesAsync_WithValidData_ShouldUpdateDatabase()
    {
        // Arrange
        var apiResponse = new
        {
            bitcoin = new
            {
                usd = 71000.0,
                eur = 65000.0
            }
        };

        var jsonResponse = JsonSerializer.Serialize(apiResponse);
        
        _mockHttpMessageHandler
            .Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(), ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(jsonResponse)
            });

        // Act
        await _coinGeckoService.UpdateExchangeRatesAsync();

        // Assert
        var exchangeRates = await _context.ExchangeRates.Where(er => er.IsActive).ToListAsync();
        Assert.Contains(exchangeRates, er => er.FromCurrency == Currency.BTC && er.ToCurrency == Currency.USD && er.Rate == 71000m);
        Assert.Contains(exchangeRates, er => er.FromCurrency == Currency.BTC && er.ToCurrency == Currency.EUR && er.Rate == 65000m);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
        _context.Dispose();
    }
}