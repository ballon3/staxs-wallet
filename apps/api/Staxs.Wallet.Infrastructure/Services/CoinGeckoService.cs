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
    private readonly string _baseUrl;
    
    // Simple in-memory cache to avoid rate limits.
    // Instance-level to avoid cross-test contamination.
    private Dictionary<string, decimal>? _cachedPrices;
    private DateTime _cacheExpiry = DateTime.MinValue;

    public CoinGeckoService(
        HttpClient httpClient,
        AppDbContext context,
        IConfiguration configuration,
        ILogger<CoinGeckoService> logger)
    {
        _httpClient = httpClient;
        _context = context;
        _logger = logger;
        _apiKey = Environment.GetEnvironmentVariable("COINGECKO_API_KEY") ?? "";
        _baseUrl = Environment.GetEnvironmentVariable("COINGECKO_BASE_URL") ?? "https://api.coingecko.com/api/v3";

        // Set up HttpClient headers only - we'll use full URLs
        _httpClient.DefaultRequestHeaders.Add("User-Agent", "StaxsWallet/1.0");
        if (!string.IsNullOrEmpty(_apiKey))
        {
            // CoinGecko uses different base URLs/headers depending on plan.
            // Default to demo (api.coingecko.com + x-cg-demo-api-key). For Pro, set:
            // COINGECKO_BASE_URL=https://pro-api.coingecko.com/api/v3 and/or COINGECKO_API_KEY_HEADER=x-cg-pro-api-key
            var headerName = Environment.GetEnvironmentVariable("COINGECKO_API_KEY_HEADER");
            if (string.IsNullOrWhiteSpace(headerName))
            {
                headerName = _baseUrl.Contains("pro-api.coingecko.com", StringComparison.OrdinalIgnoreCase)
                    ? "x-cg-pro-api-key"
                    : "x-cg-demo-api-key";
            }

            _httpClient.DefaultRequestHeaders.TryAddWithoutValidation(headerName, _apiKey);
        }
    }

    private string WithApiKey(string url)
    {
        if (string.IsNullOrEmpty(_apiKey))
        {
            return url;
        }

        // Demo plans attribute usage when the key is included as a query param.
        // Keep header support, but also append the query param automatically for the demo base URL.
        if (!_baseUrl.Contains("api.coingecko.com", StringComparison.OrdinalIgnoreCase) ||
            _baseUrl.Contains("pro-api.coingecko.com", StringComparison.OrdinalIgnoreCase))
        {
            return url;
        }

        if (url.Contains("x_cg_demo_api_key=", StringComparison.OrdinalIgnoreCase))
        {
            return url;
        }

        var separator = url.Contains('?') ? '&' : '?';
        return $"{url}{separator}x_cg_demo_api_key={Uri.EscapeDataString(_apiKey)}";
    }

    public async Task<Dictionary<string, decimal>> GetCurrentPricesAsync(string[]? currencies = null)
    {
        currencies ??= new[] { "usd", "eur" };
        
        // Check cache first (valid for 2 minutes to avoid rate limits)
        if (_cachedPrices != null && DateTime.UtcNow < _cacheExpiry)
        {
            _logger.LogInformation("Using cached CoinGecko prices");
            var cachedResult = new Dictionary<string, decimal>();
            foreach (var currency in currencies)
            {
                if (_cachedPrices.TryGetValue(currency.ToUpper(), out var price))
                {
                    cachedResult[currency.ToUpper()] = price;
                }
            }
            if (cachedResult.Count == currencies.Length)
            {
                return cachedResult;
            }
        }
        
        var currencyList = string.Join(",", currencies);
        
        try
        {
            var url = $"{_baseUrl}/simple/price?ids=bitcoin&vs_currencies={currencyList}&include_24hr_change=true";
            var response = await _httpClient.GetStringAsync(WithApiKey(url));
            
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
            
            // Cache the successful response for 2 minutes
            _cachedPrices = prices;
            _cacheExpiry = DateTime.UtcNow.AddMinutes(2);
            _logger.LogInformation("Cached CoinGecko prices for 2 minutes");
            
            return prices;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch current prices from CoinGecko, using fallback data");
            return GetFallbackCurrentPrices(currencies);
        }
    }

    public async Task<List<PriceHistoryPoint>> GetPriceHistoryAsync(string coinId = "bitcoin", string vsCurrency = "usd", int days = 7)
    {
        try
        {
            var url = $"{_baseUrl}/coins/{coinId}/market_chart?vs_currency={vsCurrency}&days={days}";
            var response = await _httpClient.GetStringAsync(WithApiKey(url));
            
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
            _logger.LogError(ex, "Failed to fetch price history from CoinGecko for {CoinId}, using fallback data", coinId);
            return GetFallbackPriceHistory(vsCurrency, days);
        }
    }

    public async Task<Dictionary<string, decimal>> GetExchangeRatesAsync()
    {
        try
        {
            var url = $"{_baseUrl}/exchange_rates";
            var response = await _httpClient.GetStringAsync(WithApiKey(url));
            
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
            // Use simple/price (BTC->fiat) as our source of truth.
            var prices = await GetCurrentPricesAsync(new[] { "usd", "eur" });
            if (!prices.TryGetValue("USD", out var btcUsd) || !prices.TryGetValue("EUR", out var btcEur))
            {
                _logger.LogWarning("CoinGecko response missing required prices");
                return;
            }

            // USD->EUR derived from BTC prices: (BTC_EUR / BTC_USD)
            var usdEur = btcEur / btcUsd;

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

            _context.ExchangeRates.AddRange(newRates);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated {Count} exchange rates from CoinGecko", newRates.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update exchange rates");
        }
    }

    private Dictionary<string, decimal> GetFallbackCurrentPrices(string[] currencies)
    {
        var prices = new Dictionary<string, decimal>();
        var basePrice = 70000m; // Base BTC price in USD
        
        foreach (var currency in currencies)
        {
            var price = currency.ToLower() switch
            {
                "usd" => basePrice,
                "eur" => basePrice * 0.92m, // Approximate EUR conversion
                _ => basePrice
            };
            prices[currency.ToUpper()] = price;
        }
        
        return prices;
    }

    private List<PriceHistoryPoint> GetFallbackPriceHistory(string vsCurrency, int days)
    {
        var history = new List<PriceHistoryPoint>();
        var basePrice = vsCurrency.ToLower() switch
        {
            "eur" => 64500m,
            _ => 70000m // USD
        };

        var startDate = DateTime.UtcNow.AddDays(-days);
        var random = new Random(42); // Seeded for consistent data

        for (int i = 0; i <= days; i++)
        {
            var date = startDate.AddDays(i);
            // Create realistic price variation
            var variation = (decimal)(random.NextDouble() * 0.1 - 0.05); // ±5% variation
            var price = basePrice * (1 + variation);
            
            history.Add(new PriceHistoryPoint
            {
                Timestamp = date,
                Price = Math.Round(price, 2)
            });
        }

        return history;
    }
}
