using Zayyen.Application.Dto.CartItem.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Carts.Queries.GetCart;

public class GetCartQueryHandler : IRequestHandler<GetCartQuery, Result<ResponseGetInfoCartDto>>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartItemRepository _cartItemRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public GetCartQueryHandler(
        ICartRepository cartRepository,
        ICartItemRepository cartItemRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseGetInfoCartDto>> Handle(GetCartQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseGetInfoCartDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
            return Result<ResponseGetInfoCartDto>.NotFound("المستخدم غير موجود");
        if (user.IsBanned)
            return Result<ResponseGetInfoCartDto>.BadRequest("المستخدم محظور");

        var cart = await _cartRepository.GetCartByUserIdAsync(userId,cancellationToken);
        if (cart == null)
            return Result<ResponseGetInfoCartDto>.NotFound("السلة غير موجودة");
        if (cart.UserId != userId)
            return Result<ResponseGetInfoCartDto>.BadRequest("لا يسمح للمستخدم الوصول الى هذه السلة");

        var cartItems = await _cartItemRepository.GetCartItemsByCartIdAsync(cart.Id,cancellationToken);
        var totalPrice = await _cartItemRepository.GetTotalPriceAsync(cart.Id,cancellationToken);

        return Result<ResponseGetInfoCartDto>.Success(new ResponseGetInfoCartDto
        {
            CartItemDto = cartItems,
            TotalPrice = totalPrice
        });

    }
}
