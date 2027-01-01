using FluentValidation;

namespace Zayyen.Application.DeliverySettings.Commands.Update;

public class UpdateDeliverySettingsCommandValidator : AbstractValidator<UpdateDeliverySettingsCommand>
{
    public UpdateDeliverySettingsCommandValidator()
    {
        const decimal MaxMoney = 100_000m;

        RuleFor(x => x.MinimumFee)
            .GreaterThanOrEqualTo(0).WithMessage("الأسعار لازم تكون صفر أو أكتر")
            .LessThanOrEqualTo(MaxMoney).WithMessage("قيمة السعر كبيرة بشكل غير منطقي");
        RuleFor(x => x.BaseFee)
            .GreaterThanOrEqualTo(0).WithMessage("الأسعار لازم تكون صفر أو أكتر")
            .LessThanOrEqualTo(MaxMoney).WithMessage("قيمة السعر كبيرة بشكل غير منطقي");
        RuleFor(x => x.PricePerKm)
            .GreaterThanOrEqualTo(0).WithMessage("الأسعار لازم تكون صفر أو أكتر")
            .LessThanOrEqualTo(MaxMoney).WithMessage("قيمة السعر كبيرة بشكل غير منطقي");
        RuleFor(x => x.ExtraStoreFee)
            .GreaterThanOrEqualTo(0).WithMessage("الأسعار لازم تكون صفر أو أكتر")
            .LessThanOrEqualTo(MaxMoney).WithMessage("قيمة السعر كبيرة بشكل غير منطقي");
        RuleFor(x => x.RoadFactor).InclusiveBetween(1, 3).WithMessage("معامل الطريق لازم يكون بين 1 و 3");
        RuleFor(x => x.MaxDistanceKm).InclusiveBetween(1, 500).WithMessage("أقصى مسافة لازم تكون بين 1 و 500 كم");
    }
}
