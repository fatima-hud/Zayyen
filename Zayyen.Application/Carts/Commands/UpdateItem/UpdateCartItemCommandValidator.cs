using FluentValidation;

namespace Zayyen.Application.Carts.Commands.UpdateItem;

public class UpdateCartItemCommandValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemCommandValidator()
    {
        RuleFor(x => x.CartItemId).GreaterThan(0).WithMessage("معرّف العنصر غير صالح");
        RuleFor(x => x.Quantity).GreaterThan(0).WithMessage("الكمية يجب ان تكون اكبر من صفر");
    }
}
