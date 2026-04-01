using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Staxs.Wallet.Api.Controllers;
using Staxs.Wallet.Application.Services;
using Xunit;

namespace Staxs.Wallet.Tests.Controllers;

public class PricesControllerTests
{
    private readonly Mock<IPriceService> _mockPriceService;
    private readonly Mock<ILogger<PricesController>> _mockLogger;
    private readonly PricesController _controller;

    public PricesControllerTests()
    {
        _mockPriceService = new Mock<IPriceService>();
        _mockLogger = new Mock<ILogger<PricesController>>();
        _controller = new PricesController(_mockPriceService.Object);
    }

    [Fact]
    public async Task GetPriceHistory_WithValidParameters_ShouldReturnOk()
    {
        // Arrange
        var expectedData = new List<PriceHistoryPoint>
        {
            new() { Timestamp = DateTime.UtcNow.AddDays(-1), Price = 70000m },
            new() { Timestamp = DateTime.UtcNow, Price = 71000m }
        };

        _mockPriceService
            .Setup(x => x.GetPriceHistoryAsync("bitcoin", "usd", 7))
            .ReturnsAsync(expectedData);

        // Act
        var result = await _controller.GetPriceHistory("bitcoin", "usd", 7);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedData = Assert.IsType<List<PriceHistoryPoint>>(okResult.Value);
        Assert.Equal(2, returnedData.Count);
        Assert.Equal(70000m, returnedData[0].Price);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(366)]
    public async Task GetPriceHistory_WithInvalidDays_ShouldReturnBadRequest(int days)
    {
        // Act
        var result = await _controller.GetPriceHistory("bitcoin", "usd", days);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result.Result);
        Assert.Equal("Days must be between 1 and 365", badRequestResult.Value);
    }

    [Fact]
    public async Task GetPriceHistory_WithDefaultParameters_ShouldUseDefaults()
    {
        // Arrange
        var expectedData = new List<PriceHistoryPoint>();
        _mockPriceService
            .Setup(x => x.GetPriceHistoryAsync("bitcoin", "usd", 7))
            .ReturnsAsync(expectedData);

        // Act
        var result = await _controller.GetPriceHistory();

        // Assert
        _mockPriceService.Verify(x => x.GetPriceHistoryAsync("bitcoin", "usd", 7), Times.Once);
        Assert.IsType<OkObjectResult>(result.Result);
    }

    [Fact]
    public async Task GetCurrentPrices_ShouldReturnOk()
    {
        // Arrange
        var expectedPrices = new Dictionary<string, decimal>
        {
            { "USD", 70000m },
            { "EUR", 64000m }
        };

        _mockPriceService
            .Setup(x => x.GetCurrentPricesAsync())
            .ReturnsAsync(expectedPrices);

        // Act
        var result = await _controller.GetCurrentPrices();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returnedPrices = Assert.IsType<Dictionary<string, decimal>>(okResult.Value);
        Assert.Equal(70000m, returnedPrices["USD"]);
        Assert.Equal(64000m, returnedPrices["EUR"]);
    }

    [Fact]
    public async Task CachePriceHistory_WithValidParameters_ShouldReturnOk()
    {
        // Arrange
        _mockPriceService
            .Setup(x => x.CachePriceHistoryAsync("bitcoin", "usd", 30))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _controller.CachePriceHistory("bitcoin", "usd", 30);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);
        _mockPriceService.Verify(x => x.CachePriceHistoryAsync("bitcoin", "usd", 30), Times.Once);
    }

    [Theory]
    [InlineData(-5)]
    [InlineData(0)]
    [InlineData(400)]
    public async Task CachePriceHistory_WithInvalidDays_ShouldReturnBadRequest(int days)
    {
        // Act
        var result = await _controller.CachePriceHistory("bitcoin", "usd", days);

        // Assert
        var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
        Assert.Equal("Days must be between 1 and 365", badRequestResult.Value);
    }
}