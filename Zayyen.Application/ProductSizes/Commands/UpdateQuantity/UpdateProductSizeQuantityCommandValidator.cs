using FluentValidation;

namespace Zayyen.Application.ProductSizes.Commands.UpdateQuantity;

public class UpdateProductSizeQuantityCommandValidator : AbstractValidator<UpdateProductSizeQuantityCommand>
{
    public UpdateProductSizeQuantityCommandValidator()
    {
        RuleFor(x => x.ProductVariantId).GreaterThan(0).WithMessage("معرّف المقاس غير صالح");
        RuleFor(x => x.Quantity).GreaterThanOrEqualTo(0).WithMessage("الكمية يجب ان تكون اكبر او يساوي 0");
    }
}
