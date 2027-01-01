using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.AesEncryption;

namespace Zayyen.Application.Orders.Queries.GetAll;

public class GetAllOrdersQueryHandler : IRequestHandler<GetAllOrdersQuery, Result<List<ResponseGetOrderDto>>>
{
    private readonly UserManager<User> _userManager;
    private readonly IOrderRepository _orderRepository;
    private readonly IAesEncryptionService _aesEncryptionService;
    private readonly ICurrentUserService _currentUserService;

    public GetAllOrdersQueryHandler(
        UserManager<User> userManager,
        IOrderRepository orderRepository,
        IAesEncryptionService aesEncryptionService,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _orderRepository = orderRepository;
        _aesEncryptionService = aesEncryptionService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseGetOrderDto>>> Handle(GetAllOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetOrderDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
            return Result<List<ResponseGetOrderDto>>.NotFound("مستخدم غير موجود");
        if (user.IsBanned)
            return Result<List<ResponseGetOrderDto>>.BadRequest("مستخدم محظور");

        var orders = await _orderRepository.GetAllOrderAsync(userId);
        var res = orders.Select(order =>
        {
            var isDelivered = order.Status == enOrderStatus.Delivered && order.FinalTotal != null;
            return new ResponseGetOrderDto
            {
                Id = order.Id,
                // المسلّم: اللي دفعته فعلاً. غير هيك: القطع + التوصيل
                TotalPrice = isDelivered ? order.FinalTotal!.Value : order.TotalPrice + order.DeliveryFee,
                DeliveryFee = order.DeliveryFee,
                FinalTotal = order.FinalTotal,
                AllReturned = order.AllReturned,
                Address = _aesEncryptionService.Decrypt(order.Address),
                Status = order.Status,
                CreatedAt = order.CreatedAt,
                DeliveredAt = order.DeliveredAt
            };
        }).ToList();

        return Result<List<ResponseGetOrderDto>>.Success(res);
    }
}
