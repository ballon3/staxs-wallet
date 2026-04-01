using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;

namespace Staxs.Wallet.Infrastructure.Services;

public class CoinGeckoService : ICoinGeckoService
{
    private readonly HttpClient _httpClient;
    private readonly AppDbContext _context;
    private readonly ILogger<CoinGeckoService> _logger;
    private readonly string _apiKey;
    private readonly string _baseUrl = "https://api.coingecko.com/api/v3";

    public CoinGeckoService(
        HttpClient httpClient,
        AppDbContext context,
        IConfiguration configuration,
        ILogger<CoinGeckoService> logger)
    {
        _httpClient = httpClient;
        _context = context;
        _logger = logger;
        _apiKey = configuration["CoinGecko:ApiKey"] ?? "";

        // Set up HttpClient
        _httpClient.BaseAddress = new Uri(_baseUrl);
        if (!string.IsNullOrEmpty(_apiKey))
        {
            _httpClient.DefaultRequestHeaders.Add("x-cg-demo-api-key", _apiKey);
        }
    }

    public async Task<Dictionary<string, decimal>> GetCurrentPricesAsync(string[] currencies = null)
    {
        currencies ??= new[] { "usd", "eur" };
        var currencyList = string.Join(",", currencies);
        
        try
        {
            var endpoint = $"/simple/price?ids=bitcoin&vs_currencies={currencyList}&include_24hr_change=true";
            var response = await _httpClient.GetStringAsync(endpoint);
            
            var jsonDoc = JsonDocument.Parse(response);
            var bitcoinData = jsonDoc.RootElement.GetProperty("bitcoin");
            
            var prices = new Dictionary<string, decimal>();
            foreach (var currency in currencies)
            {
                if (bitcoinData.TryGetProperty(currency, out var priceElement))
                {
                    prices[currency.ToUpper()] = priceElement.GetDecimal();
                }
            }
            
            return prices;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch current prices from CoinGecko");
            return new Dictionary<string, decimal>();
        }
    }

    public async Task<List<PriceHistoryPoint>> GetPriceHistoryAsync(string coinId = "bitcoin", string vsCurrency = "usd", int days = 7)
    {
        try
        {
            var endpoint = $"/coins/{coinId}/market_chart?vs_currency={vsCurrency}&days={days}";
            var response = await _httpClient.GetStringAsync(endpoint);
            
            var jsonDoc = JsonDocument.Parse(response);
            var pricesArray = jsonDoc.RootElement.GetProperty("prices");
            
            var history = new List<PriceHistoryPoint>();
            foreach (var pricePoint in pricesArray.EnumerateArray())
            {
                var timestamp = DateTimeOffset.FromUnixTimeMilliseconds(pricePoint[0].GetInt64()).DateTime;
                var price = pricePoint[1].GetDecimal();
                
                history.Add(new PriceHistoryPoint
                {
                    Timestamp = timestamp,
                    Price = price
                });
            }
            
            return history;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch price history from CoinGecko for {CoinId}", coinId);
            return new List<PriceHistoryPoint>();
        }
    }

    public async Task<Dictionary<string, decimal>> GetExchangeRatesAsync()
    {
        try
        {
            var endpoint = "/exchange_rates";
            var response = await _httpClient.GetStringAsync(endpoint);
            
            var jsonDoc = JsonDocument.Parse(response);
            var rates = jsonDoc.RootElement.GetProperty("rates");
            
            var exchangeRates = new Dictionary<string, decimal>();
            
            // Get BTC rates (BTC is the base in CoinGecko exchange rates)
            if (rates.TryGetProperty("usd", out var usdRate))
            {
                exchangeRates["BTC_USD"] = 1m / usdRate.GetProperty("value").GetDecimal(); // Inverse because CoinGecko gives 1 USD = X BTC
            }
            
            if (rates.TryGetProperty("eur", out var eurRate))
            {
                exchangeRates["BTC_EUR"] = 1m / eurRate.GetProperty("value").GetDecimal(); // Inverse
            }

            // For USD/EUR, we can calculate from the USD and EUR to BTC rates
            if (exchangeRates.ContainsKey("BTC_USD") && exchangeRates.ContainsKey("BTC_EUR"))
            {
                // USD to EUR = (1/BTC_USD) / (1/BTC_EUR) = BTC_EUR / BTC_USD
                exchangeRates["USD_EUR"] = exchangeRates["BTC_EUR"] / exchangeRates["BTC_USD"];
            }
            
            return exchangeRates;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch exchange rates from CoinGecko");
            return new Dictionary<string, decimal>();
        }
    }

    public async Task UpdateExchangeRatesAsync()
    {
        try
        {
            var rates = await GetExchangeRatesAsync();
            if (!rates.Any())
            {
                _logger.LogWarning("No exchange rates received from CoinGecko");
                return;
            }

            var now = DateTime.UtcNow;
            var validUntil = now.AddHours(1); // Rates valid for 1 hour

            // Deactivate old rates
            var oldRates = await _context.ExchangeRates
                .Where(er => er.IsActive)
                .ToListAsync();
            
            foreach (var oldRate in oldRates)
            {
                oldRate.IsActive = false;
            }

            // Create new rates
            var newRates = new List<ExchangeRate>();

            if (rates.TryGetValue("BTC_USD", out var btcUsd))
            {
                newRates.Add(new ExchangeRate
                {
                    Id = Guid.NewGuid(),
                    FromCurrency = Currency.BTC,
                    ToCurrency = Currency.USD,
                    Rate = btcUsd,
                    CreatedAt = now,
                    ValidUntil = validUntil,
                    IsActive = true
                });
            }

            if (rates.TryGetValue("BTC_EUR", out var btcEur))
            {
                newRates.Add(new ExchangeRate
                {
                    Id = Guid.NewGuid(),
                    FromCurrency = Currency.BTC,
                    ToCurrency = Currency.EUR,
                    Rate = btcEur,
                    CreatedAt = now,
                    ValidUntil = validUntil,
                    IsActive = true
                });
            }

            if (rates.TryGetValue("USD_EUR", out var usdEur))
            {
                newRates.Add(new ExchangeRate
                {
                    Id = Guid.NewGuid(),
                    FromCurrency = Currency.USD,
                    ToCurrency = Currency.EUR,
                    Rate = usdEur,
                    CreatedAt = now,
                    ValidUntil = validUntil,
                    IsActive = true
                });
            }

            _context.ExchangeRates.AddRange(newRates);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated {Count} exchange rates from CoinGecko", newRates.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update exchange rates");
        }
    }
}