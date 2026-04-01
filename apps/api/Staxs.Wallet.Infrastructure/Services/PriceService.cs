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
            
            // Cache the new data (optional - could be done in background)
            if (liveData.Any())
            {
                _ = Task.Run(() => CachePriceHistoryAsync(coinId, vsCurrency, days));
            }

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
            return await _coinGeckoService.GetCurrentPricesAsync(new[] { "usd", "eur" });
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
}