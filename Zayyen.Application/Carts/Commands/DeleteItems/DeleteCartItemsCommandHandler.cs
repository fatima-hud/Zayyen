using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Carts.Commands.DeleteItems;

public class DeleteCartItemsCommandHandler : IRequestHandler<DeleteCartItemsCommand, Result>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartItemRepository _cartItemRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public DeleteCartItemsCommandHandler(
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

    public async Task<Result> Handle(DeleteCartItemsCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
            return Result.NotFound("المستخدم غير موجود");
        if (user.IsBanned)
            return Result.BadRequest("المستخدم محظور");

        var cart = await _cartRepository.GetCartByUserIdAsync(userId,cancellationToken);
        if (cart == null)
            return Result.NotFound("السلة غير موجودة");
        if (userId != cart.UserId)
            return Result.BadRequest("لا يسمح للمستخدم الوصول الى هذه السلة");

        // الفحص قبل الاستعلام (كان بعده)
        if (request.CartItemIds == null || !request.CartItemIds.Any())
            return Result.BadRequest("لا يوجد عناصر في السلة");

        var cartItems = await _cartItemRepository.GetItemsByListIdsAsync(cart.Id, request.CartItemIds,cancellationToken);
        if (cartItems.Count != request.CartItemIds.Count)
            return Result.NotFound("بعض العناصر غير موجودة في السلة");

        await _cartItemRepository.DeleteRangeAsync(cartItems,cancellationToken);
        return Result.Success();

    }
}
