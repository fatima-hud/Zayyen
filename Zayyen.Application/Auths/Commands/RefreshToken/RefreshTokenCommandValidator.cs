using FluentValidation;
using Zayyen.Application.Auths.Commands.RefreshToken;

public class RefreshTokenCommandValidator
    : AbstractValidator<RefreshTokenCommand>
{
    public RefreshTokenCommandValidator()
    {
        RuleFor(x => x.AccessToken)
            .NotEmpty()
            .WithMessage("Access Token مطلوب");

        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage("Refresh Token مطلوب");
    }
}