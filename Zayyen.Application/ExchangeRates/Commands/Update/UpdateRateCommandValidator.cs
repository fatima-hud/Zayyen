using FluentValidation;

namespace Zayyen.Application.ExchangeRates.Commands.Update;

public class UpdateRateCommandValidator : AbstractValidator<UpdateRateCommand>
{
    public UpdateRateCommandValidator()
    {
        RuleFor(x => x.UsdToSyp).GreaterThan(0).WithMessage("Invalidrate");
    }
}
