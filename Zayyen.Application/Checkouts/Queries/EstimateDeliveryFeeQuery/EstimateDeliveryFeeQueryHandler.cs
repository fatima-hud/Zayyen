using Zayyen.Application.Dto.DeliverySettings;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.DeliveryFeeServices;

namespace Zayyen.Application.Checkouts.Queries.EstimateDeliveryFeeQuery;

public sealed class EstimateDeliveryFeeQueryHandler : IRequestHandler<EstimateDeliveryFeeQuery, Result<DeliveryFeeResponseDto>>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartItemRepository _cartItemRepository;
    private readonly IDeliveryFeeService _deliveryFeeService;
    private readonly ICurrentUserService _currentUserService;

    public EstimateDeliveryFeeQueryHandler(ICartRepository cartRepository, ICartItemRepository cartItemRepository, IDeliveryFeeService deliveryFeeService, ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
        _deliveryFeeService = deliveryFeeService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<DeliveryFeeResponseDto>> Handle(EstimateDeliveryFeeQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
      
        if(userId is null)
        {
            return Result<DeliveryFeeResponseDto>.UnAuthorized("user not authorize");
        }
        // التحقق من الإحداثيات
        if (request.CustomerLat < -90 || request.CustomerLat > 90 ||
            request.CustomerLng < -180 || request.CustomerLng > 180)
        {
            return Result<DeliveryFeeResponseDto>.BadRequest(
                "إحداثيات الموقع غير صحيحة");
        }

        // جلب سلة المستخدم
        var cart = await _cartRepository.GetCartByUserIdAsync(userId, cancellationToken);
        if (cart == null)
        {
            return Result<DeliveryFeeResponseDto>.NotFound(
                "السلة غير موجودة");
        }

        // جلب عناصر السلة
        var cartItems = await _cartItemRepository.GetCartItemsByCartIdAsync(cart.Id, cancellationToken);
        if (cartItems.Count == 0)
        {
            return Result<DeliveryFeeResponseDto>.BadRequest(
                "السلة فارغة");
        }

        // استخراج المتاجر من السلة نفسها
        var storeIds = cartItems
            .Select(x => x.StoreId)
            .Distinct()
            .ToList();

        if (storeIds.Count == 0)
        {
            return Result<DeliveryFeeResponseDto>.BadRequest(
                "لم يتم العثور على متاجر في السلة");
        }

        // حساب أجرة التوصيل
        var feeRequest = new DeliveryFeeRequestDto
        {
            CustomerLat = request.CustomerLat,
            CustomerLng = request.CustomerLng,
            StoreIds = storeIds
        };

        return await _deliveryFeeService.EstimateAsync(feeRequest, cancellationToken);

    }
}
