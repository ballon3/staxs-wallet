using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Staxs.Wallet.Application.DTOs.Auth;
using Staxs.Wallet.Application.DTOs.Conversion;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Staxs.Wallet.Tests.Integration;

[Collection("IntegrationTests")]
public class ConversionIntegrationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ConversionIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureServices(services =>
            {
                // Set unique database name for this test class
                Environment.SetEnvironmentVariable("TEST_DB_NAME", "ConversionTestDb_" + Guid.NewGuid());
            });
        });

        _client = _factory.CreateClient();
    }

    [Fact]
    public async Task ConvertCurrency_ValidRequest_ShouldReturnSuccess()
    {
        // Arrange
        await SeedTestDataAsync();
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var conversionRequest = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "BTC",
            Amount = 100m
        };

        var json = JsonSerializer.Serialize(conversionRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/conversions", content);

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ConversionResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        Assert.NotNull(result);
        Assert.True(result.Success);
        Assert.Equal(100m, result.FromAmount);
        Assert.True(result.Rate > 0);
        Assert.True(result.ToAmount > 0);
        Assert.NotEqual(Guid.Empty, result.ReferenceGroupId);
    }

    [Fact]
    public async Task ConvertCurrency_InsufficientFunds_ShouldReturnBadRequest()
    {
        // Arrange
        await SeedTestDataAsync();
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var conversionRequest = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "BTC",
            Amount = 10000m // More than user has
        };

        var json = JsonSerializer.Serialize(conversionRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/conversions", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        Assert.Contains("don't have enough", responseContent);
    }

    [Fact]
    public async Task ConvertCurrency_InvalidCurrency_ShouldReturnBadRequest()
    {
        // Arrange
        await SeedTestDataAsync();
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var conversionRequest = new ConversionRequest
        {
            FromCurrency = "INVALID",
            ToCurrency = "BTC",
            Amount = 100m
        };

        var json = JsonSerializer.Serialize(conversionRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/conversions", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ConvertCurrency_SameCurrencies_ShouldReturnBadRequest()
    {
        // Arrange
        await SeedTestDataAsync();
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var conversionRequest = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "USD",
            Amount = 100m
        };

        var json = JsonSerializer.Serialize(conversionRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/conversions", content);

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task ConvertCurrency_WithoutToken_ShouldReturnUnauthorized()
    {
        // Arrange
        var conversionRequest = new ConversionRequest
        {
            FromCurrency = "USD",
            ToCurrency = "BTC",
            Amount = 100m
        };

        var json = JsonSerializer.Serialize(conversionRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // Act
        var response = await _client.PostAsync("/api/conversions", content);

        // Assert
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetExchangeRate_ValidCurrencies_ShouldReturnRate()
    {
        // Arrange
        await SeedTestDataAsync();
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/conversions/rate?fromCurrency=USD&toCurrency=BTC");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseContent = await response.Content.ReadAsStringAsync();
        var rate = JsonSerializer.Deserialize<decimal>(responseContent);

        Assert.True(rate > 0);
    }

    [Fact]
    public async Task GetExchangeRate_MissingParameters_ShouldReturnBadRequest()
    {
        // Arrange
        await SeedTestDataAsync();
        var token = await GetAuthTokenAsync();
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/api/conversions/rate?fromCurrency=USD");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<string> GetAuthTokenAsync()
    {
        var loginRequest = new LoginRequest
        {
            Email = "testuser@example.com",
            Password = "Password123!"
        };

        var json = JsonSerializer.Serialize(loginRequest);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _client.PostAsync("/api/auth/login", content);
        response.EnsureSuccessStatusCode();

        var responseContent = await response.Content.ReadAsStringAsync();
        var authResponse = JsonSerializer.Deserialize<AuthResponse>(responseContent, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return authResponse!.Token;
    }

    private async Task SeedTestDataAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        // Ensure database is created
        await context.Database.EnsureCreatedAsync();

        // Clear existing data
        context.Transactions.RemoveRange(context.Transactions);
        context.ExchangeRates.RemoveRange(context.ExchangeRates);
        context.WalletAccounts.RemoveRange(context.WalletAccounts);
        context.Users.RemoveRange(context.Users);
        await context.SaveChangesAsync();

        // Create test user
        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = "testuser@example.com",
            Username = "testuser",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Password123!"),
            Role = UserRole.User,
            Status = UserStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        // Create wallet accounts
        var accounts = new[]
        {
            new WalletAccount
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Currency = Currency.USD,
                Balance = 1000m,
                CreatedAt = DateTime.UtcNow
            },
            new WalletAccount
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Currency = Currency.BTC,
                Balance = 0.1m,
                CreatedAt = DateTime.UtcNow
            },
            new WalletAccount
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Currency = Currency.EUR,
                Balance = 800m,
                CreatedAt = DateTime.UtcNow
            }
        };

        // Create exchange rates
        var exchangeRates = new[]
        {
            new ExchangeRate
            {
                Id = Guid.NewGuid(),
                FromCurrency = Currency.USD,
                ToCurrency = Currency.BTC,
                Rate = 0.000014m, // ~$71,429 per BTC
                IsActive = true,
                ValidUntil = DateTime.UtcNow.AddDays(1)
            },
            new ExchangeRate
            {
                Id = Guid.NewGuid(),
                FromCurrency = Currency.USD,
                ToCurrency = Currency.EUR,
                Rate = 0.92m,
                IsActive = true,
                ValidUntil = DateTime.UtcNow.AddDays(1)
            },
            new ExchangeRate
            {
                Id = Guid.NewGuid(),
                FromCurrency = Currency.BTC,
                ToCurrency = Currency.USD,
                Rate = 70000m,
                IsActive = true,
                ValidUntil = DateTime.UtcNow.AddDays(1)
            }
        };

        context.Users.Add(user);
        context.WalletAccounts.AddRange(accounts);
        context.ExchangeRates.AddRange(exchangeRates);

        await context.SaveChangesAsync();
    }
}
