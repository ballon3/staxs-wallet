using System.ComponentModel.DataAnnotations;

namespace Staxs.Wallet.Application.DTOs.Conversion;

public class ConversionRequest
{
    [Required]
    public required string FromCurrency { get; set; }

    [Required]
    public required string ToCurrency { get; set; }

    [Required]
    [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
    public decimal Amount { get; set; }
}

public class ConversionResponse
{
    public bool Success { get; set; }
    public Guid ReferenceGroupId { get; set; }
    public decimal Rate { get; set; }
    public decimal FromAmount { get; set; }
    public decimal ToAmount { get; set; }
}