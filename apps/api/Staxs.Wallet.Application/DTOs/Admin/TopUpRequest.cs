namespace Staxs.Wallet.Application.DTOs.Admin;

public class TopUpRequest
{
    public Guid UserId { get; set; }
    public string Currency { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
}