using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Orders.Commands.UpdateDriverLocation;

public class UpdateDriverLocationCommandHandler : IRequestHandler<UpdateDriverLocationCommand, Result<bool>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICurrentUserService _currentUserService;

    public UpdateDriverLocationCommandHandler(
        IOrderRepository orderRepository,
        ICurrentUserService currentUserService)
    {
        _orderRepository = orderRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<bool>> Handle(UpdateDriverLocationCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<bool>.UnAuthorized("المستخدم غير مسجل الدخول");

        // تحقق من صحة الإحداثيات
        if (request.Latitude < -90 || request.Latitude > 90 || request.Longitude < -180 || request.Longitude > 180)
            return Result<bool>.BadRequest("إحداثيات غير صالحة");

        var ok = await _orderRepository.UpdateDriverLocationAsync(userId, request.OrderId, request.Latitude, request.Longitude);
        return ok ? Result<bool>.Success(true) : Result<bool>.NotFound("الطلب غير موجود أو غير مسند لك");
    }
}
