using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.OrderItems.Queries.GetOrderDetails;

public class GetOrderDetailsQueryHandler : IRequestHandler<GetOrderDetailsQuery, Result<List<ResponseOrderItemDto>>>
{
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly UserManager<User> _userManager;
    private readonly IOrderRepository _orderRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetOrderDetailsQueryHandler(
        IOrderItemRepository orderItemRepository,
        UserManager<User> userManager,
        IOrderRepository orderRepository,
        ICurrentUserService currentUserService)
    {
        _orderItemRepository = orderItemRepository;
        _userManager = userManager;
        _orderRepository = orderRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseOrderItemDto>>> Handle(GetOrderDetailsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseOrderItemDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<List<ResponseOrderItemDto>>.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<List<ResponseOrderItemDto>>.BadRequest("مستخدم محظور");
        }

        var order = await _orderRepository.GetByIdAsync(request.OrderId,cancellationToken);
        if (order == null)
        {
            return Result<List<ResponseOrderItemDto>>.NotFound("الطلب غير موجود");
        }

        var userRoles = await _userManager.GetRolesAsync(user);
        var isSuperAdmin = userRoles.Contains("SuperAdmin");
        var isAssignedDriver = userRoles.Contains("Driver") && order.DriverId == userId;

        if (order.UserId != userId && !isSuperAdmin && !isAssignedDriver)
        {
            return Result<List<ResponseOrderItemDto>>.BadRequest("غير مصرح لك الوصول لهذا الطلب");
        }

        var orderItems = await _orderItemRepository.GetOrderItemsAsync(request.OrderId);
        var ret = orderItems.Select(e => new ResponseOrderItemDto
        {
            Id = e.Id,
            UserId = order.UserId,
            OrderId = request.OrderId,
            StoreId = e.Product.StoreId,
            StoreName = e.Product.Store?.StoreName ?? "المتجر غير متوفر",
            ProductId = e.ProductId,
            Quantity = e.Quantity,
            Price = e.Price,
            Color = e.Color,
            ColorHex = e.ColorHexCode,
            Size = e.Size,
            Image = e.Product.ProductImages
                .Where(c => c.Color == e.Color && !c.IsDeleted)
                .OrderByDescending(c => c.IsMain)
                .ThenBy(c => c.SortOrder)
                .Select(c => c.ImageUrl)
                .FirstOrDefault()
                ?? e.Product.Image,
            FulfillmentStatus = e.FulfillmentStatus,
        }).ToList();

        return Result<List<ResponseOrderItemDto>>.Success(ret);

    }
}
