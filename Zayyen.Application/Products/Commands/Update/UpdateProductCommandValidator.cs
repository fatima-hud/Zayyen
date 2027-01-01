using FluentValidation;

namespace Zayyen.Application.Products.Commands.Update
{
    public class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
    {
        public UpdateProductCommandValidator()
        {


            RuleFor(x => x.ProductId)
                           .GreaterThan(0)
                           .WithMessage("معرّف المنتج غير صالح");
            RuleFor(x => x.DiscountPercentage).InclusiveBetween(1, 100).When(x => x.DiscountPercentage.HasValue).WithMessage("نسبة الخصم يجب أن تكون بين 1 و100");
            When(x => x.DiscountPercentage.HasValue, () =>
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
            RuleFor(x => x.Price).GreaterThan(0).When(x => x.Price.HasValue).WithMessage("السعر يجب ان يكون اكبر من الصفر ");
            RuleFor(x => x.Name).MaximumLength(100).When(x => !string.IsNullOrEmpty(x.Name)).WithMessage("اسم المنتج يجب ألا يتجاوز 100 حرف");
            RuleFor(x => x.Description) .MaximumLength(500).When(x => x.Description != null) .WithMessage("وصف المنتج يجب ألا يتجاوز 500 حرف");
            RuleFor(x => x.Occasion).IsInEnum().When(x => x.Occasion.HasValue).WithMessage("المناسبات غير صالحة");
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100) .When(x => x.Name != null).WithMessage("اسم المنتج غير صالح");
            RuleFor(x => x.Description).NotEmpty().MaximumLength(100).When(x => x.Name != null).WithMessage("اسم المنتج غير صالح");
   
        }
    }
}










