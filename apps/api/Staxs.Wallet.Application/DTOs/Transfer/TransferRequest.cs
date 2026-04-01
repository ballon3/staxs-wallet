using System.ComponentModel.DataAnnotations;

namespace Staxs.Wallet.Application.DTOs.Transfer;

public class TransferRequest
{
    [Required]
    [EmailAddress]
    public required string ToEmail { get; set; }

    [Required]
    public required string Currency { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    public string? Description { get; set; }
}

public class TransferResponse
{
    public Guid TransactionId { get; set; }
    public required string Status { get; set; }
    public required string Message { get; set; }
    public decimal NewBalance { get; set; }
}