using FluentValidation;

namespace Zayyen.Application.Stores.Commands.UpdateStoreLocation
{
    public class UpdateStoreLocationCommandValidator
        : AbstractValidator<UpdateStoreLocationCommand>
    {
        public UpdateStoreLocationCommandValidator()
        {
            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90)
                .WithMessage("يجب أن يكون خط العرض بين -90 و 90");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180)
                .WithMessage("يجب أن يكون خط الطول بين -180 و 180");

            RuleFor(x => x)
                .Must(x => x.Latitude != 0 || x.Longitude != 0)
                .WithMessage("الإحداثيات غير صحيحة");
        }
    }
}
