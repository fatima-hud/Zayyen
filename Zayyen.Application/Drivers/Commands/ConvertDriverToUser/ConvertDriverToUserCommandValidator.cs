using FluentValidation;

namespace Zayyen.Application.Drivers.Commands.ConvertDriverToUser;

public class ConvertDriverToUserCommandValidator : AbstractValidator<ConvertDriverToUserCommand>
{
    public ConvertDriverToUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("البريد الإلكتروني مطلوب")
            .EmailAddress().WithMessage("البريد الإلكتروني غير صالح");
    }
}
