using Zayyen.Application.Dto.CartItem.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Carts.Commands.UpdateItem;

public class UpdateCartItemCommandHandler : IRequestHandler<UpdateCartItemCommand, Result<ResponseUpdateQuantityItemInCartDto>>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartItemRepository _cartItemRepository;
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public UpdateCartItemCommandHandler(
        ICartRepository cartRepository,
        ICartItemRepository cartItemRepository,
        IProductVariantRepository productVariantRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
        _productVariantRepository = productVariantRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseUpdateQuantityItemInCartDto>> Handle(UpdateCartItemCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseUpdateQuantityItemInCartDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
            return Result<ResponseUpdateQuantityItemInCartDto>.NotFound("المستخدم غير موجود");
        if (user.IsBanned)
            return Result<ResponseUpdateQuantityItemInCartDto>.BadRequest("المستخدم محظور");

        var cartItem = await _cartItemRepository.GetByIdAsync(request.CartItemId,cancellationToken);
        if (cartItem == null)
            return Result<ResponseUpdateQuantityItemInCartDto>.NotFound("العنصر غير موجود في السلة");

        var cart = await _cartRepository.GetByIdAsync(cartItem.CartId,cancellationToken);
        if (cart == null)
            return Result<ResponseUpdateQuantityItemInCartDto>.NotFound("السلة غير موجودة");
        if (cart.UserId != userId)
            return Result<ResponseUpdateQuantityItemInCartDto>.BadRequest("لا يسمح للمستخدم الوصول الى هذه السلة");

        var variant = await _productVariantRepository.GetByIdAsync(cartItem.ProductVariantId,cancellationToken);
        // ← بدل _productSizeRepository
        if (variant == null)
            return Result<ResponseUpdateQuantityItemInCartDto>.NotFound("المنتج غير موجود");
        if (request.Quantity <= 0)
            return Result<ResponseUpdateQuantityItemInCartDto>.BadRequest("الكمية يجب ان تكون اكبر من صفر");
        if (variant.Quantity < request.Quantity)
            return Result<ResponseUpdateQuantityItemInCartDto>.BadRequest($"الكمية المتوفرة من المنتج {variant.Quantity} اقل من الطلب");

        cartItem.Quantity = request.Quantity;
        await _cartItemRepository.UpdateAsync(cartItem,cancellationToken);

        return Result<ResponseUpdateQuantityItemInCartDto>.Success(new ResponseUpdateQuantityItemInCartDto
        {
            CartItemId = cartItem.Id,
            Quantity = cartItem.Quantity
        });

    }
}
