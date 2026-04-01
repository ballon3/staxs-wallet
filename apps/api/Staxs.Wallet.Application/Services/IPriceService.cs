namespace Staxs.Wallet.Application.Services;

public interface IPriceService
{
    Task<List<PriceHistoryPoint>> GetPriceHistoryAsync(string coinId = "bitcoin", string vsCurrency = "usd", int days = 7);
    Task<Dictionary<string, decimal>> GetCurrentPricesAsync();
    Task CachePriceHistoryAsync(string coinId = "bitcoin", string vsCurrency = "usd", int days = 7);
}