using FluentValidation;

namespace Zayyen.Application.Orders.Commands.UpdateDriverLocation;

public class UpdateDriverLocationCommandValidator : AbstractValidator<UpdateDriverLocationCommand>
{
    public UpdateDriverLocationCommandValidator()
    {
        RuleFor(x => x.OrderId).GreaterThan(0).WithMessage("معرّف الطلب غير صالح");
        RuleFor(x => x.Latitude).InclusiveBetween(-90, 90).WithMessage("إحداثيات غير صالحة");
        RuleFor(x => x.Longitude).InclusiveBetween(-180, 180).WithMessage("إحداثيات غير صالحة");
    }
}
