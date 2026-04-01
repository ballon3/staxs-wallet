using FluentValidation;
using Staxs.Wallet.Application.DTOs.Transfer;
using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Application.Validators.Transfer;

public class TransferRequestValidator : AbstractValidator<TransferRequest>
{
    public TransferRequestValidator()
    {
        RuleFor(x => x.ToEmail)
            .NotEmpty()
            .WithMessage("Recipient email is required")
            .EmailAddress()
            .WithMessage("Recipient email must be a valid email address");

        RuleFor(x => x.Currency)
            .NotEmpty()
            .WithMessage("Currency is required")
            .Must(BeValidCurrency)
            .WithMessage("Currency must be BTC, USD, or EUR");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than zero")
            .LessThanOrEqualTo(100000000) // 100M limit - reasonable for validation
            .WithMessage("Amount cannot exceed 100,000,000");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters");
    }

    private static bool BeValidCurrency(string currency)
    {
        return Enum.TryParse<Currency>(currency, true, out _);
    }
}