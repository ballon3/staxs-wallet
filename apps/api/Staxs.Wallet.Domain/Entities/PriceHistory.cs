using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Domain.Entities;

public class PriceHistory
{
    public Guid Id { get; set; }
    public string CoinId { get; set; } = "bitcoin"; // CoinGecko coin identifier
    public Currency Currency { get; set; } = Currency.USD; // Price currency (USD, EUR)
    public decimal Price { get; set; }
    public DateTime Timestamp { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}