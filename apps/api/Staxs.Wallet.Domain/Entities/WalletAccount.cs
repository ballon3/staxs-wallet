using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Domain.Entities;

public class WalletAccount
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public Currency Currency { get; set; }
    public decimal Balance { get; set; } = 0m;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User User { get; set; } = null!;
    public ICollection<Transaction> DebitTransactions { get; set; } = new List<Transaction>();
    public ICollection<Transaction> CreditTransactions { get; set; } = new List<Transaction>();
}