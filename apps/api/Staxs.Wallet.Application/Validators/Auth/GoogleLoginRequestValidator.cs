using FluentValidation;
using Staxs.Wallet.Application.DTOs.Auth;

namespace Staxs.Wallet.Application.Validators.Auth;

public class GoogleLoginRequestValidator : AbstractValidator<GoogleLoginRequest>
{
    public GoogleLoginRequestValidator()
    {
        RuleFor(x => x.IdToken)
            .NotEmpty()
            .WithMessage("ID token is required")
            .MinimumLength(10)
            .WithMessage("ID token appears to be invalid");
    }
}