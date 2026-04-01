using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Domain.Entities;

public class ExchangeRate
{
    public Guid Id { get; set; }
    public Currency FromCurrency { get; set; }
    public Currency ToCurrency { get; set; }
    public decimal Rate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ValidUntil { get; set; }
    public bool IsActive { get; set; } = true;
}