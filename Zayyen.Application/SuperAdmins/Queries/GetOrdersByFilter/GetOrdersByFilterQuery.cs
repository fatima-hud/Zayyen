using Zayyen.Application.Dto.Order.Response;

namespace Zayyen.Application.SuperAdmins.Queries.GetOrdersByFilter
{
    public class GetOrdersByFilterQuery : IRequest<Result<List<ResponseAddOrderDto>>>
    {
        public enOrderStatus OrderStatus { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public bool? IsPickup { get; set; } = null;
    }
}
