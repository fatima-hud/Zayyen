using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.AesEncryption;

namespace Zayyen.Application.Orders.Queries.GetAll;

public class GetAllOrdersQuery : IRequest<Result<List<ResponseGetOrderDto>>>
{
}
