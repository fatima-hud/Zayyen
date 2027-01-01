using FluentValidation;

namespace Zayyen.Application.Products.Commands.Add
{
    public class AddProductCommandValidator : AbstractValidator<AddProductCommand>
    {
        public AddProductCommandValidator()
        {
         
            RuleFor(x => x.Name)
                .NotEmpty()
                .WithMessage("اسم المنتج مطلوب")
                .MaximumLength(100)
                .WithMessage("اسم المنتج يجب ألا يتجاوز 100 حرف");

            RuleFor(x => x.Description)
                .NotEmpty()
                .WithMessage("وصف المنتج مطلوب")
                .MaximumLength(500)
                .WithMessage("وصف المنتج يجب ألا يتجاوز 500 حرف");

            RuleFor(x => x.Image)
                .NotNull()
                .WithMessage("صورة المنتج مطلوبة");

            RuleFor(x => x.Price)
                .GreaterThan(0)
                .WithMessage("سعر المنتج يجب أن يكون أكبر من صفر");

            RuleFor(x => x.DiscountPrecentage)
                .InclusiveBetween(1, 100)
                .When(x => x.DiscountPrecentage.HasValue)
                .WithMessage("نسبة الخصم يجب أن تكون بين 1 و100");

            When(x => x.DiscountPrecentage.HasValue, () =>
            {
                RuleFor(x => x.DiscountStartDate)
                    .NotNull()
                    .WithMessage("تاريخ بداية الخصم مطلوب");

                RuleFor(x => x.DiscountEndDate)
                    .NotNull()
                    .WithMessage("تاريخ نهاية الخصم مطلوب");

                RuleFor(x => x.DiscountEndDate)
                    .GreaterThan(x => x.DiscountStartDate)
                    .When(x => x.DiscountStartDate.HasValue &&
                               x.DiscountEndDate.HasValue)
                    .WithMessage("تاريخ نهاية الخصم يجب أن يكون بعد تاريخ بدايته");
            });
        }
    }
}