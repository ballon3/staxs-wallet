using Staxs.Wallet.Domain.Entities;

namespace Staxs.Wallet.Application.Services;

public interface ICoinGeckoService
{
    Task<Dictionary<string, decimal>> GetCurrentPricesAsync(string[]? currencies = null);
    Task<List<PriceHistoryPoint>> GetPriceHistoryAsync(string coinId = "bitcoin", string vsCurrency = "usd", int days = 7);
    Task<Dictionary<string, decimal>> GetExchangeRatesAsync();
    Task UpdateExchangeRatesAsync();
}

public class PriceHistoryPoint
{
    public DateTime Timestamp { get; set; }
    public decimal Price { get; set; }
}