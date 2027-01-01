using FluentValidation;

namespace Zayyen.Application.Orders.Commands.DriverSetStatus;

public class DriverSetStatusCommandValidator : AbstractValidator<DriverSetStatusCommand>
{
    public DriverSetStatusCommandValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("معرّف الطلب غير صالح");
        RuleFor(x => x.NewStatus).IsInEnum().WithMessage("حالة غير مسموحة");
    }
}
