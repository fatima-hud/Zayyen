using FluentValidation;

namespace Zayyen.Application.Drivers.Commands.ConvertUserToDriver;

public class ConvertUserToDriverCommandValidator : AbstractValidator<ConvertUserToDriverCommand>
{
    public ConvertUserToDriverCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("البريد الإلكتروني مطلوب")
            .EmailAddress().WithMessage("البريد الإلكتروني غير صالح");
    }
}
