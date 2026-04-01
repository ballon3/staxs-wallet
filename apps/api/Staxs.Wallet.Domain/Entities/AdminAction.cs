using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Domain.Entities;

public enum AdminActionType
{
    UserBan,
    UserUnban,
    UserFreeze,
    UserUnfreeze,
    Topup,
    Withdrawal,
    Other
}

public class AdminAction
{
    public Guid Id { get; set; }
    public Guid AdminUserId { get; set; }
    public Guid? TargetUserId { get; set; }
    public AdminActionType Type { get; set; }
    public string? Description { get; set; }
    public string? Metadata { get; set; } // JSON for additional data
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public User AdminUser { get; set; } = null!;
    public User? TargetUser { get; set; }
}