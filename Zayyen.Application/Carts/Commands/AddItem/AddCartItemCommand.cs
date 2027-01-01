using Zayyen.Application.Dto.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Carts.Commands.AddItem;

public class AddCartItemCommand : IRequest<Result<ResponseCartItemDto>>
{
    public int ProductVariantId { get; set; }
    public int Quantity { get; set; }
}
