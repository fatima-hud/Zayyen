using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.AesEncryption;

namespace Zayyen.Application.Orders.Queries.GetDriverOrders;

public class GetDriverOrdersQuery : IRequest<Result<List<ResponseGetOrderDto>>>
{
}
