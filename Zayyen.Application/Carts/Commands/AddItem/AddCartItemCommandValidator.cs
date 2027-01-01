using FluentValidation;

namespace Zayyen.Application.Carts.Commands.AddItem;

public class AddCartItemCommandValidator : AbstractValidator<AddCartItemCommand>
{
    public AddCartItemCommandValidator()
    {
        RuleFor(x => x.ProductVariantId).GreaterThan(0).WithMessage("معرّف مقاس المنتج غير صالح");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("الكمية يجب ان تكون اكبر من صفر");
    }
}
