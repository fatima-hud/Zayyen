using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Orders.Commands.DriverSetStatus;

public class DriverSetStatusCommandHandler : IRequestHandler<DriverSetStatusCommand, Result<bool>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICurrentUserService _currentUserService;

    public DriverSetStatusCommandHandler(
        IOrderRepository orderRepository,
        ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(DriverSetStatusCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<bool>.UnAuthorized("المستخدم غير مسجل الدخول");

        // السائق مسموح له بس هدول الانتقالين
        if (request.NewStatus != enOrderStatus.OutOfDelivery && request.NewStatus != enOrderStatus.Delivered)
            return Result<bool>.BadRequest("حالة غير مسموحة");

        var order = await _orderRepository.GetOrderByDriverAsync(request.OrderId, userId);
        if (order == null) return Result<bool>.BadRequest("الطلب غير موجود أو غير مسند لك");

        var validTransition =
            (request.NewStatus == enOrderStatus.OutOfDelivery && order.Status == enOrderStatus.Processing) ||
            (request.NewStatus == enOrderStatus.Delivered && order.Status == enOrderStatus.OutOfDelivery);

        if (!validTransition) return Result<bool>.BadRequest("انتقال الحالة غير صحيح");

        if (request.NewStatus == enOrderStatus.Delivered && !order.IsPickup && order.FinalTotal == null)
            return Result<bool>.BadRequest("حدد حالة العناصر أولاً");

        order.Status = request.NewStatus;
        if (request.NewStatus == enOrderStatus.Delivered) order.DeliveredAt = DateTime.UtcNow;

        await _orderRepository.SaveChangesAsync();
        return Result<bool>.Success(true);
    }
}
