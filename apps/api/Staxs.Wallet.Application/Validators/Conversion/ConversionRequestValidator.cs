using FluentValidation;
using Staxs.Wallet.Application.DTOs.Conversion;
using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Application.Validators.Conversion;

public class ConversionRequestValidator : AbstractValidator<ConversionRequest>
{
    public ConversionRequestValidator()
    {
        RuleFor(x => x.FromCurrency)
            .NotEmpty()
            .WithMessage("From currency is required")
            .Must(BeValidCurrency)
            .WithMessage("From currency must be BTC, USD, or EUR");

        RuleFor(x => x.ToCurrency)
            .NotEmpty()
            .WithMessage("To currency is required")
            .Must(BeValidCurrency)
            .WithMessage("To currency must be BTC, USD, or EUR");

        RuleFor(x => x)
            .Must(x => x.FromCurrency != x.ToCurrency)
            .WithMessage("From and To currencies must be different");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than zero")
            .LessThanOrEqualTo(100000000) // 100M limit - reasonable for validation
            .WithMessage("Amount cannot exceed 100,000,000");
    }

    private static bool BeValidCurrency(string currency)
    {
        return Enum.TryParse<Currency>(currency, true, out _);
    }
}