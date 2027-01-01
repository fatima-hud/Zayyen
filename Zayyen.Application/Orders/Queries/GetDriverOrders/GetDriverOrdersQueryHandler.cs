using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.AesEncryption;

namespace Zayyen.Application.Orders.Queries.GetDriverOrders;

public class GetDriverOrdersQueryHandler : IRequestHandler<GetDriverOrdersQuery, Result<List<ResponseGetOrderDto>>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IAesEncryptionService _aesEncryptionService;
    private readonly ICurrentUserService _currentUserService;

    public GetDriverOrdersQueryHandler(
        IOrderRepository orderRepository,
        IAesEncryptionService aesEncryptionService,
        ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _aesEncryptionService = aesEncryptionService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseGetOrderDto>>> Handle(GetDriverOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetOrderDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var orders = await _orderRepository.GetDriverOrdersAsync(userId);
        foreach (var o in orders)
        {
            if (!string.IsNullOrEmpty(o.Address))
            {
                try
                {
                    o.Address = _aesEncryptionService.Decrypt(o.Address);
                }
                catch
                {
                    o.Address = null;
                }
            }
        }

        return Result<List<ResponseGetOrderDto>>.Success(orders);
    }
}
