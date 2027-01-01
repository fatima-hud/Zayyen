using Zayyen.Application.Dto.Order.Response;

namespace Zayyen.Application.OrderItems.Queries.GetOrderDetails;

public class GetOrderDetailsQuery : IRequest<Result<List<ResponseOrderItemDto>>>
{
    public int OrderId { get; set; }
}
