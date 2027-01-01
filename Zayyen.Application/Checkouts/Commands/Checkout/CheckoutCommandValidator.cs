using FluentValidation;

namespace Zayyen.Application.Checkouts.Commands.Checkout
{
    public class CheckoutCommandValidator : AbstractValidator<CheckoutCommand>
    {
        public CheckoutCommandValidator()
        {
            RuleFor(x => x.Address)
                .NotEmpty()
                .When(x => !x.IsPickup)
                .WithMessage("العنوان مطلوب");

            RuleFor(x => x.Latitude)
                .NotNull()
                .When(x => !x.IsPickup)
                .WithMessage("موقع التوصيل مطلوب");

            RuleFor(x => x.Longitude)
                .NotNull()
                .When(x => !x.IsPickup)
                .WithMessage("موقع التوصيل مطلوب");

            RuleFor(x => x.Latitude)
                .Must(x => x.HasValue && x.Value >= -90 && x.Value <= 90)
                .When(x => !x.IsPickup && x.Latitude.HasValue)
                .WithMessage("إحداثيات غير صحيحة");

            RuleFor(x => x.Longitude)
                .Must(x => x.HasValue && x.Value >= -180 && x.Value <= 180)
                .When(x => !x.IsPickup && x.Longitude.HasValue)
                .WithMessage("إحداثيات غير صحيحة");
        }
    }
}