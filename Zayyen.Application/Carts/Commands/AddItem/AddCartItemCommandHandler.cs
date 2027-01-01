using Zayyen.Application.Dto.Response;
using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Carts.Commands.AddItem;

public class AddCartItemCommandHandler : IRequestHandler<AddCartItemCommand, Result<ResponseCartItemDto>>
{
    private readonly ICartRepository _cartRepository;
    private readonly ICartItemRepository _cartItemRepository;
    private readonly IProductRepository _productRepository;
    private readonly IProductImageRepository _productImageRepository;
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public AddCartItemCommandHandler(
        ICartRepository cartRepository,
        ICartItemRepository cartItemRepository,
        IProductRepository productRepository,
        IProductImageRepository productImageRepository,
        IProductVariantRepository productVariantRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _cartRepository = cartRepository;
        _cartItemRepository = cartItemRepository;
        _productRepository = productRepository;
        _productImageRepository = productImageRepository;
        _productVariantRepository = productVariantRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseCartItemDto>> Handle(AddCartItemCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseCartItemDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
            return Result<ResponseCartItemDto>.NotFound("المستخدم غير موجود");
        if (user.IsBanned)
            return Result<ResponseCartItemDto>.BadRequest("المستخدم محظور");

        var trans = await _cartRepository.BeginTransactionAsync();
        try
        {
            var userCart = await _cartRepository.GetCartByUserIdAsync(userId,cancellationToken);
            if (userCart == null)
            {
                userCart = new Cart
                {
                    UserId = userId
                };
                await _cartRepository.AddAsync(userCart,cancellationToken);
            }

            // ProductSizeId بالواجهة = ProductVariant.Id
            var variant = await _productVariantRepository.GetByIdAsync(request.ProductVariantId,cancellationToken);
            if (variant == null)
            {
                await trans.RollbackAsync();
                return Result<ResponseCartItemDto>.NotFound("مقاس المنتج غير موجود");
            }

            var product = await _productRepository.GetByIdAsync(variant.ProductId,cancellationToken);
            if (product == null)
            {
                await trans.RollbackAsync();
                return Result<ResponseCartItemDto>.NotFound("المنتج غير موجود");
            }

            if (product.IsDeleted)
            {
                await trans.RollbackAsync();
                return Result<ResponseCartItemDto>.BadRequest("المنتج محذوف مسبقا");
            }

            if (request.Quantity <= 0)
            {
                await trans.RollbackAsync();
                return Result<ResponseCartItemDto>.BadRequest("الكمية يجب ان تكون اكبر من 1");
            }

            // صورة اللون (الرئيسية)
            var colorImages = await _productImageRepository.GetByColorAsync(variant.ProductId, variant.Color);
            var mainImage = colorImages.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).FirstOrDefault();

            var cartItem = await _cartItemRepository.GetExistingItemAsync(userCart.Id, variant.Id,cancellationToken);
            var available = variant.Quantity;

            if (cartItem != null)
            {
                var newQuantity = cartItem.Quantity + request.Quantity;
                if (available < newQuantity)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCartItemDto>.BadRequest($"الكمية المتوفرة ({available}) اقل من الطلب");
                }
                cartItem.Quantity = newQuantity;
                await _cartItemRepository.UpdateAsync(cartItem,cancellationToken);
            }
            else
            {
                if (available < request.Quantity)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCartItemDto>.BadRequest($"الكمية المتوفرة ({available}) اقل من الطلب");
                }
                cartItem = new CartItem
                {
                    CartId = userCart.Id,
                    ProductVariantId = variant.Id, // ⚠️ إذا غيّرتي اسم العمود بـ CartItem لـ ProductVariantId، عدّليها هون
                    Quantity = request.Quantity
                };
                await _cartItemRepository.AddAsync(cartItem,cancellationToken);
            }

            var res = new ResponseCartItemDto
            {
                StoreId = product.StoreId,
                CartId = cartItem.CartId,
                ProductId = product.Id,
                ProductImage = mainImage?.ImageUrl,
                Size = variant.Size,
                Color = variant.Color,
                ColorHexCode = variant.ColorHexCode,
                Quantity = cartItem.Quantity,
                Price = product.Price,
                PriceAfterDiscount = product.PriceAfterDiscount
            };

            await trans.CommitAsync();
            return Result<ResponseCartItemDto>.Success(res);
        }
        catch (Exception)
        {
            await trans.RollbackAsync();
            return Result<ResponseCartItemDto>.Failure("خطا داخلي", failureType: ResultFailureType.InternalError);
        }

    }
}
