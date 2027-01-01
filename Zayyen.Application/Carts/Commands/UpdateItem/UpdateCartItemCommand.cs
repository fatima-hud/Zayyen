using Zayyen.Application.Dto.CartItem.Response;

namespace Zayyen.Application.Carts.Commands.UpdateItem;

public class UpdateCartItemCommand : IRequest<Result<ResponseUpdateQuantityItemInCartDto>>
{
    public int CartItemId { get; set; }
    public int Quantity { get; set; }
}
