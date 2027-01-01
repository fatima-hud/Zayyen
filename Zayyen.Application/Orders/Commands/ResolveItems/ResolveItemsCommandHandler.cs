using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Orders.Commands.ResolveItems;

public class ResolveItemsCommandHandler : IRequestHandler<ResolveItemsCommand, Result<ResponseResolveItemsDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly ICurrentUserService _currentUserService;

    public ResolveItemsCommandHandler(
        IOrderRepository orderRepository,
        IProductVariantRepository productVariantRepository,
        ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _productVariantRepository = productVariantRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseResolveItemsDto>> Handle(ResolveItemsCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseResolveItemsDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var order = await _orderRepository.GetOrderByDriverAsync(request.OrderId, userId);
        if (order == null)
            return Result<ResponseResolveItemsDto>.NotFound("الطلب غير موجود أو غير مسند لك");
        if (order.Status != enOrderStatus.OutOfDelivery)
            return Result<ResponseResolveItemsDto>.BadRequest("الطلب ليس بحالة توصيل");
        if (order.FinalTotal != null)
            return Result<ResponseResolveItemsDto>.BadRequest("تم تحديد حالة العناصر مسبقاً");

        // لازم قرار عن كل العناصر، بدون تكرار وبدون عناصر غريبة
        var itemIds = order.Items.Select(i => i.Id).ToHashSet();
        var decisionIds = request.Items.Select(i => i.OrderItemId).ToList();
        if (decisionIds.Count != decisionIds.Distinct().Count() || !itemIds.SetEquals(decisionIds))
            return Result<ResponseResolveItemsDto>.BadRequest("لازم تحدد حالة كل العناصر مرة وحدة");

        foreach (var d in request.Items)
        {
            var item = order.Items.First(i => i.Id == d.OrderItemId);
            item.FulfillmentStatus = d.Keep ? ItemFulfillmentStatus.Kept : ItemFulfillmentStatus.Returned;
            item.ReturnedAt = d.Keep ? null : DateTime.UtcNow;
        }

        var keptTotal = order.Items
            .Where(i => i.FulfillmentStatus == ItemFulfillmentStatus.Kept)
            .Sum(i => i.Price * i.Quantity);

        order.AllReturned = order.Items.All(i => i.FulfillmentStatus == ItemFulfillmentStatus.Returned);
        // الإرجاع الكلي: رسوم التوصيل فقط
        order.FinalTotal = keptTotal + order.DeliveryFee;

        // إرجاع المخزون للعناصر المرتجعة
        foreach (var item in order.Items.Where(i => i.FulfillmentStatus == ItemFulfillmentStatus.Returned))
        {
            var stock = await _productVariantRepository.GetProductSizeByProductColorAndSizeAsync(item.ProductId, item.Color, item.Size);
            if (stock != null) stock.Quantity += item.Quantity;
        }

        await _orderRepository.SaveChangesAsync();
        return Result<ResponseResolveItemsDto>.Success(new ResponseResolveItemsDto
        {
            OrderId = order.Id,
            KeptTotal = keptTotal,
            DeliveryFee = order.DeliveryFee,
            FinalTotal = order.FinalTotal.Value,
            AllReturned = order.AllReturned
        });
    }
}
