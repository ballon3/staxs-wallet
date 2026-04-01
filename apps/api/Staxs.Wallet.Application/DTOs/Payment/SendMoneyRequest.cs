using System.ComponentModel.DataAnnotations;

namespace Staxs.Wallet.Application.DTOs.Payment;

public class SendMoneyRequest
{
    [Required]
    public required Guid RecipientUserId { get; set; }

    [Required]
    public required string Currency { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }

    public string? Description { get; set; }
}

public class SendMoneyResponse
{
    public bool Success { get; set; }
    public Guid ReferenceGroupId { get; set; }
}

public class PaymentHistoryItem
{
    public Guid Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Currency { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Direction { get; set; } = string.Empty; // "debit" or "credit"
    public string? Description { get; set; }
    public string CounterpartyUsername { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}