using Zayyen.Application.Dto.Order.Response;

namespace Zayyen.Application.Orders.Queries.GetTracking;

public class GetOrderTrackingQuery : IRequest<Result<ResponseOrderTrackingDto>>
{
    public int OrderId { get; set; }
}
