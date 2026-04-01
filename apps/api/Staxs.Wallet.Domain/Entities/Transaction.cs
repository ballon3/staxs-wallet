using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Domain.Entities;

public class Transaction
{
    public Guid Id { get; set; }
    public TransactionType Type { get; set; }
    public TransactionStatus Status { get; set; } = TransactionStatus.Pending;
    public Currency Currency { get; set; }
    public decimal Amount { get; set; }
    public string? Description { get; set; }
    
    // For transfers and similar transactions with two parties
    public Guid? FromUserId { get; set; }
    public Guid? ToUserId { get; set; }
    public Guid? FromWalletAccountId { get; set; }
    public Guid? ToWalletAccountId { get; set; }
    
    // For conversions
    public Currency? FromCurrency { get; set; }
    public Currency? ToCurrency { get; set; }
    public decimal? ExchangeRate { get; set; }
    
    // For grouping related transactions (e.g., conversion involves two transactions)
    public Guid? ReferenceGroupId { get; set; }
    
    // For bounty-related transactions
    public Guid? BountyId { get; set; }
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User? FromUser { get; set; }
    public User? ToUser { get; set; }
    public WalletAccount? FromWalletAccount { get; set; }
    public WalletAccount? ToWalletAccount { get; set; }
    public Bounty? Bounty { get; set; }
}