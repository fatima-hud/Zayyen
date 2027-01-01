using Zayyen.Application.Dto.Order.Response;

namespace Zayyen.Application.Orders.Commands.ResolveItems;

public class ResolveItemsCommand : IRequest<Result<ResponseResolveItemsDto>>
{
    public int OrderId { get; set; }
    public List<ItemDecisionDto> Items { get; set; } = new();
}
public class ItemDecisionDto
{
    public int OrderItemId { get; set; }
    public bool Keep { get; set; }
}
