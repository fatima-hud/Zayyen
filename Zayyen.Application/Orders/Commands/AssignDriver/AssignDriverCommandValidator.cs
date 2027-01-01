using FluentValidation;

namespace Zayyen.Application.Orders.Commands.AssignDriver;

public class AssignDriverCommandValidator : AbstractValidator<AssignDriverCommand>
{
    public AssignDriverCommandValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("معرّف الطلب غير صالح");
        RuleFor(x => x.DriverId).NotEmpty().WithMessage("معرّف السائق مطلوب");
    }
}
