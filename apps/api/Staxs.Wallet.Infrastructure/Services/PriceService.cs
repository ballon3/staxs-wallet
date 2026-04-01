using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Staxs.Wallet.Application.Services;
using Staxs.Wallet.Domain.Entities;
using Staxs.Wallet.Domain.Enums;
using Staxs.Wallet.Infrastructure.Data;

namespace Staxs.Wallet.Infrastructure.Services;

public class PriceService : IPriceService
{
    private readonly ICoinGeckoService _coinGeckoService;
    private readonly AppDbContext _context;
    private readonly ILogger<PriceService> _logger;

    public PriceService(
        ICoinGeckoService coinGeckoService,
        AppDbContext context,
        ILogger<PriceService> logger)
    {
        _coinGeckoService = coinGeckoService;
        _context = context;
        _logger = logger;
    }

    public async Task<List<PriceHistoryPoint>> GetPriceHistoryAsync(string coinId = "bitcoin", string vsCurrency = "usd", int days = 7)
    {
        // First try to get from cache (database)
        var currency = vsCurrency.ToUpper() switch
        {
            "USD" => Currency.USD,
            "EUR" => Currency.EUR,
            _ => Currency.USD
        };

        var cutoffTime = DateTime.UtcNow.AddDays(-days - 1); // Extra day for buffer
        var cachedData = await _context.PriceHistories
            .Where(ph => ph.CoinId == coinId && ph.Currency == currency && ph.Timestamp >= cutoffTime)
            .OrderBy(ph => ph.Timestamp)
            .ToListAsync();

        // If we have recent cached data, use it
        var latestCachedTime = cachedData.LastOrDefault()?.Timestamp;
        var isDataFresh = latestCachedTime.HasValue && latestCachedTime.Value > DateTime.UtcNow.AddHours(-2);

        if (isDataFresh && cachedData.Any())
        {
            _logger.LogInformation("Using cached price history data for {CoinId}/{Currency}", coinId, vsCurrency);
            return cachedData.Select(ph => new PriceHistoryPoint
            {
                Timestamp = ph.Timestamp,
                Price = ph.Price
            }).ToList();
        }

        // Otherwise fetch from CoinGecko
        try
        {
            var liveData = await _coinGeckoService.GetPriceHistoryAsync(coinId, vsCurrency, days);
            
            // Cache the new data (removed background task to avoid context disposal issues)
            // TODO: Implement proper background service with service scope for caching
            // For now, caching is done synchronously via the explicit cache endpoint

            return liveData;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch price history, falling back to cached data");
            
            // Fallback to cached data even if stale
            if (cachedData.Any())
            {
                return cachedData.Select(ph => new PriceHistoryPoint
                {
                    Timestamp = ph.Timestamp,
                    Price = ph.Price
                }).ToList();
            }

            return new List<PriceHistoryPoint>();
        }
    }

    public async Task<Dictionary<string, decimal>> GetCurrentPricesAsync()
    {
        try
        {
            var prices = await _coinGeckoService.GetCurrentPricesAsync(new[] { "usd", "eur" });
            
            // If we got live prices, update the exchange rates in the database for dashboard use
            if (prices.Count > 0)
            {
                _ = Task.Run(() => UpdateExchangeRatesFromPricesAsync(prices));
            }
            
            return prices;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to fetch current prices");
            return new Dictionary<string, decimal>();
        }
    }

    public async Task CachePriceHistoryAsync(string coinId = "bitcoin", string vsCurrency = "usd", int days = 7)
    {
        try
        {
            var currency = vsCurrency.ToUpper() switch
            {
                "USD" => Currency.USD,
                "EUR" => Currency.EUR,
                _ => Currency.USD
            };

            // Get fresh data from CoinGecko
            var priceData = await _coinGeckoService.GetPriceHistoryAsync(coinId, vsCurrency, days);
            if (!priceData.Any())
            {
                return;
            }

            // Clear old cached data for this coin/currency
            var cutoffTime = DateTime.UtcNow.AddDays(-days - 2);
            var oldData = await _context.PriceHistories
                .Where(ph => ph.CoinId == coinId && ph.Currency == currency && ph.Timestamp < cutoffTime)
                .ToListAsync();

            if (oldData.Any())
            {
                _context.PriceHistories.RemoveRange(oldData);
            }

            // Add new data (avoid duplicates)
            var existingTimestamps = await _context.PriceHistories
                .Where(ph => ph.CoinId == coinId && ph.Currency == currency)
                .Select(ph => ph.Timestamp)
                .ToHashSetAsync();

            var newPriceHistories = priceData
                .Where(p => !existingTimestamps.Contains(p.Timestamp))
                .Select(p => new PriceHistory
                {
                    Id = Guid.NewGuid(),
                    CoinId = coinId,
                    Currency = currency,
                    Price = p.Price,
                    Timestamp = p.Timestamp,
                    CreatedAt = DateTime.UtcNow
                })
                .ToList();

            if (newPriceHistories.Any())
            {
                _context.PriceHistories.AddRange(newPriceHistories);
                await _context.SaveChangesAsync();
                
                _logger.LogInformation("Cached {Count} new price history points for {CoinId}/{Currency}", 
                    newPriceHistories.Count, coinId, vsCurrency);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to cache price history for {CoinId}/{Currency}", coinId, vsCurrency);
        }
    }

    private async Task UpdateExchangeRatesFromPricesAsync(Dictionary<string, decimal> prices)
    {
        try
        {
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

            // Create new rates from the live prices
            var newRates = new List<ExchangeRate>();

            if (prices.TryGetValue("USD", out var btcUsd))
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

            if (prices.TryGetValue("EUR", out var btcEur))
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

            // Calculate USD/EUR rate from BTC rates if we have both
            if (prices.TryGetValue("USD", out var usdPrice) && prices.TryGetValue("EUR", out var eurPrice))
            {
                var usdToEur = eurPrice / usdPrice; // USD to EUR = EUR_per_BTC / USD_per_BTC
                newRates.Add(new ExchangeRate
                {
                    Id = Guid.NewGuid(),
                    FromCurrency = Currency.USD,
                    ToCurrency = Currency.EUR,
                    Rate = usdToEur,
                    CreatedAt = now,
                    ValidUntil = validUntil,
                    IsActive = true
                });
            }

            _context.ExchangeRates.AddRange(newRates);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated {Count} exchange rates from live CoinGecko prices", newRates.Count);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update exchange rates from live prices");
        }
    }
}