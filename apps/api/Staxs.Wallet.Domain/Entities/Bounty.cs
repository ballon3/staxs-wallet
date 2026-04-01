using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Domain.Entities;

public enum BountyStatus
{
    Open,
    Assigned,
    Funded,
    InProgress,
    Completed,
    Paid,
    Cancelled
}

public class Bounty
{
    public Guid Id { get; set; }
    public Guid WorkspaceId { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public Currency RewardCurrency { get; set; }
    public decimal RewardAmount { get; set; }
    public BountyStatus Status { get; set; } = BountyStatus.Open;
    public Guid? AssigneeUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public Workspace Workspace { get; set; } = null!;
    public User? AssigneeUser { get; set; }
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}