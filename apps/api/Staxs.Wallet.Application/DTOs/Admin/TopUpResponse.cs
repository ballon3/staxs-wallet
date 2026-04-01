namespace Staxs.Wallet.Application.DTOs.Admin;

public class TopUpResponse
{
    public bool Success { get; set; }
    public Guid? TransactionId { get; set; }
    public decimal NewBalance { get; set; }
}