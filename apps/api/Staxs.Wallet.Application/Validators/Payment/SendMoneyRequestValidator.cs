using FluentValidation;
using Staxs.Wallet.Application.DTOs.Payment;
using Staxs.Wallet.Domain.Enums;

namespace Staxs.Wallet.Application.Validators.Payment;

public class SendMoneyRequestValidator : AbstractValidator<SendMoneyRequest>
{
    public SendMoneyRequestValidator()
    {
        RuleFor(x => x.RecipientUserId)
            .NotEmpty()
            .WithMessage("Recipient user ID is required");

        RuleFor(x => x.Currency)
            .NotEmpty()
            .WithMessage("Currency is required")
            .Must(BeValidCurrency)
            .WithMessage("Currency must be BTC, USD, or EUR");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .WithMessage("Amount must be greater than zero")
            .LessThanOrEqualTo(1000000)
            .WithMessage("Amount cannot exceed 1,000,000");

        RuleFor(x => x.Description)
            .MaximumLength(500)
            .WithMessage("Description cannot exceed 500 characters");
    }

    private static bool BeValidCurrency(string currency)
    {
        return Enum.TryParse<Currency>(currency, true, out _);
    }
}