using FluentValidation;

namespace Zayyen.Application.Carts.Commands.DeleteItems;

public class DeleteCartItemsCommandValidator : AbstractValidator<DeleteCartItemsCommand>
{
    public DeleteCartItemsCommandValidator()
    {
        RuleFor(x => x.CartItemIds).NotEmpty().WithMessage("لا يوجد عناصر في السلة");
    }
}
