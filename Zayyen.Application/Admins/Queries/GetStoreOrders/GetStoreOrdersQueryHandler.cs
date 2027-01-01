using Zayyen.Application.Dto.Admin.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Admins.Queries.GetStoreOrders;

public class GetStoreOrdersQueryHandler : IRequestHandler<GetStoreOrdersQuery, Result<ResponseStoreOrdersDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetStoreOrdersQueryHandler(
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        IOrderItemRepository orderItemRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _storeRepository = storeRepository;
        _orderItemRepository = orderItemRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseStoreOrdersDto>> Handle(GetStoreOrdersQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseStoreOrdersDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var admin = await _userManager.FindByIdAsync(userId);
        if (admin == null || admin.IsDeleted)
            return Result<ResponseStoreOrdersDto>.NotFound("الادمن غير موجود");

        var store = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId, cancellationToken);
        if (store == null)
            return Result<ResponseStoreOrdersDto>.NotFound("المتجر غير موجود");

        if (request.From.HasValue && request.To.HasValue && request.From > request.To)
            return Result<ResponseStoreOrdersDto>.BadRequest("تاريخ البداية أكبر من تاريخ النهاية");

        var rows = await _orderItemRepository.GetStoreOrderRowsAsync(store.Id, request.From, request.To);

        var orders = rows
            .GroupBy(r => r.OrderId)
            .Select(g =>
            {
                var first = g.First();
                var isDelivered = first.Status == enOrderStatus.Delivered;

                var items = g.Select(r => new StoreOrderItemDto
                {
                    ProductId = r.ProductId,
                    ProductName = r.ProductName,
                    Image = r.Image,
                    Color = r.Color,
                    ColorHexCode = r.ColorHexCode,
                    Size = r.Size,
                    Quantity = r.Quantity,
                    Price = r.Price,
                    LineTotal = r.Price * r.Quantity,
                    FulfillmentStatus = r.FulfillmentStatus
                }).ToList();

                // طلب مسلّم وكل قطعة المتجر مرتجعة
                var allReturned = isDelivered &&
                    g.All(r => r.FulfillmentStatus == ItemFulfillmentStatus.Returned);

                // المسلّم: بس القطع المستلمة بتنحسب
                var total = isDelivered
                    ? g.Where(r => r.FulfillmentStatus == ItemFulfillmentStatus.Kept).Sum(r => r.Price * r.Quantity)
                    : items.Sum(x => x.LineTotal);

                return new
                {
                    Status = first.Status,
                    AllReturned = allReturned,
                    Dto = new StoreOrderDto
                    {
                        Id = g.Key,
                        Status = allReturned ? "Returned" : first.Status.ToString(),
                        CreatedAt = first.CreatedAt,
                        IsPickup = first.IsPickup,
                        Items = items,
                        TotalPrice = total
                    }
                };
            })
            .ToList();

        List<StoreOrderDto> Pick(enOrderStatus s) =>
            orders.Where(o => o.Status == s && !o.AllReturned)
                .Select(o => o.Dto)
                .OrderByDescending(o => o.CreatedAt)
                .ToList();

        var returned = orders.Where(o => o.AllReturned)
            .Select(o => o.Dto)
            .OrderByDescending(o => o.CreatedAt)
            .ToList();

        // الملخص: بدون الملغي وبدون المرتجع الكلي
        var valid = orders
            .Where(o => o.Status != enOrderStatus.Cancelled && !o.AllReturned)
            .Select(o => o.Dto)
            .ToList();

        var sales = valid.Sum(o => o.TotalPrice);

        var res = new ResponseStoreOrdersDto
        {
            Processing = Pick(enOrderStatus.Processing),
            OutOfDelivery = Pick(enOrderStatus.OutOfDelivery),
            Delivered = Pick(enOrderStatus.Delivered),
            Cancelled = Pick(enOrderStatus.Cancelled),
            Returned = returned,
            Summary = new StoreOrdersSummaryDto
            {
                OrdersCount = valid.Count,
                TotalSales = sales,
                AverageOrder = valid.Count > 0 ? Math.Round(sales / valid.Count) : 0,
                ReturnedCount = returned.Count
            }
        };

        return Result<ResponseStoreOrdersDto>.Success(res);
    }
}
