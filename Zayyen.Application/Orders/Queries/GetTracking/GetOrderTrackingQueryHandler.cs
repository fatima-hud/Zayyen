using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.AesEncryption;

namespace Zayyen.Application.Orders.Queries.GetTracking;

public class GetOrderTrackingQueryHandler : IRequestHandler<GetOrderTrackingQuery, Result<ResponseOrderTrackingDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IOrderRepository _orderRepository;
    private readonly IAesEncryptionService _aesEncryptionService;
    private readonly ICurrentUserService _currentUserService;

    public GetOrderTrackingQueryHandler(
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

    public async Task<Result<ResponseOrderTrackingDto>> Handle(GetOrderTrackingQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseOrderTrackingDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
            return Result<ResponseOrderTrackingDto>.NotFound("مستخدم غير موجود");

        var isSuperAdmin = await _userManager.IsInRoleAsync(user, "SuperAdmin");
        var isDriver = await _userManager.IsInRoleAsync(user, "Driver");

        var tracking = await _orderRepository.GetTrackingAsync(request.OrderId, userId, isSuperAdmin, isDriver);
        if (tracking == null)
            return Result<ResponseOrderTrackingDto>.NotFound("الطلب غير موجود");

        if (!string.IsNullOrEmpty(tracking.Address))
        {
            try
            {
                tracking.Address = _aesEncryptionService.Decrypt(tracking.Address);
            }
            catch
            {
                // إذا فشل الفك، ما بنكشف النص المشفّر
                tracking.Address = null;
            }
        }

        return Result<ResponseOrderTrackingDto>.Success(tracking);
    }
}
