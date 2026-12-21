using Zayyen.Application.Dto.CartItem.Request;
using Zayyen.Application.Dto.CartItem.Response;
using Zayyen.Application.Dto.Request;
using Zayyen.Application.Dto.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Results;
using Zayyen.Application.Abstacts;
using Microsoft.AspNetCore.Identity;

namespace Zayyen.Application.Services.CartItems
{
    public class CartItemService : ICartItemService
    {
        private readonly ICartItemRepository _cartItemRepository;
        private readonly ICartRepository _cartRepository;
        private readonly IProductRepository _productRepository;
        private readonly UserManager<User> _userManager;
        private readonly IProductImageRepository _productImageRepository;
        // ← بدل IProductColorRepository
        private readonly IProductVariantRepository _productVariantRepository;

        public CartItemService(
            ICartItemRepository cartItemRepository,
            ICartRepository cartRepository,
            IProductRepository productRepository,
            UserManager<User> userManager,
            IProductImageRepository productImageRepository,
            IProductVariantRepository productVariantRepository)
        {
            _cartItemRepository = cartItemRepository;
            _cartRepository = cartRepository;
            _productRepository = productRepository;
            _userManager = userManager;
            _productImageRepository = productImageRepository;
            _productVariantRepository = productVariantRepository;
        }

        public async Task<Result<ResponseCartItemDto>> AddAsync(string userId, RequestCartItemDto dto,CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return Result<ResponseCartItemDto>.NotFound("المستخدم غير موجود");
            if (user.IsBanned)
                return Result<ResponseCartItemDto>.BadRequest("المستخدم محظور");

            var trans = await _cartRepository.BeginTransactionAsync();
            try
            {
                var userCart = await _cartRepository.GetCartByUserIdAsync(userId);
                if (userCart == null)
                {
                    userCart = new Cart
                    {
                        UserId = userId
                    };
                    await _cartRepository.AddAsync(userCart,cancellationToken);
                }

                // ProductSizeId بالواجهة = ProductVariant.Id
                var variant = await _productVariantRepository.GetByIdAsync(dto.ProductVariantId);
                if (variant == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCartItemDto>.NotFound("مقاس المنتج غير موجود");
                }

                var product = await _productRepository.GetByIdAsync(variant.ProductId);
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

                if (dto.Quantity <= 0)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCartItemDto>.BadRequest("الكمية يجب ان تكون اكبر من 1");
                }

                // صورة اللون (الرئيسية)
                var colorImages = await _productImageRepository.GetByColorAsync(variant.ProductId, variant.Color);
                var mainImage = colorImages.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).FirstOrDefault();

                var cartItem = await _cartItemRepository.GetExistingItemAsync(userCart.Id, variant.Id);
                var available = variant.Quantity;

                if (cartItem != null)
                {
                    var newQuantity = cartItem.Quantity + dto.Quantity;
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
                    if (available < dto.Quantity)
                    {
                        await trans.RollbackAsync();
                        return Result<ResponseCartItemDto>.BadRequest($"الكمية المتوفرة ({available}) اقل من الطلب");
                    }
                    cartItem = new CartItem
                    {
                        CartId = userCart.Id,
                        ProductVariantId = variant.Id, // ⚠️ إذا غيّرتي اسم العمود بـ CartItem لـ ProductVariantId، عدّليها هون
                        Quantity = dto.Quantity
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

        public async Task<Result> DeleteAsync(string userId, RequestDeleteItemsFromCartDto request,CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return Result.NotFound("المستخدم غير موجود");
            if (user.IsBanned)
                return Result.BadRequest("المستخدم محظور");

            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                return Result.NotFound("السلة غير موجودة");
            if (userId != cart.UserId)
                return Result.BadRequest("لا يسمح للمستخدم الوصول الى هذه السلة");

            // الفحص قبل الاستعلام (كان بعده)
            if (request.cartItemIds == null || !request.cartItemIds.Any())
                return Result.BadRequest("لا يوجد عناصر في السلة");

            var cartItems = await _cartItemRepository.GetItemsByListIdsAsync(cart.Id, request.cartItemIds);
            if (cartItems.Count != request.cartItemIds.Count)
                return Result.NotFound("بعض العناصر غير موجودة في السلة");

            await _cartItemRepository.DeleteRangeAsync(cartItems,cancellationToken);
            return Result.Success();
        }

        public async Task<Result<ResponseGetInfoCartDto>> GetItemsFromCartIdAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return Result<ResponseGetInfoCartDto>.NotFound("المستخدم غير موجود");
            if (user.IsBanned)
                return Result<ResponseGetInfoCartDto>.BadRequest("المستخدم محظور");

            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
                return Result<ResponseGetInfoCartDto>.NotFound("السلة غير موجودة");
            if (cart.UserId != userId)
                return Result<ResponseGetInfoCartDto>.BadRequest("لا يسمح للمستخدم الوصول الى هذه السلة");

            var cartItems = await _cartItemRepository.GetCartItemsByCartIdAsync(cart.Id);
            var totalPrice = await _cartItemRepository.GetTotalPriceAsync(cart.Id);

            return Result<ResponseGetInfoCartDto>.Success(new ResponseGetInfoCartDto
            {
                CartItemDto = cartItems,
                TotalPrice = totalPrice
            });
        }

        public async Task<Result<ResponseUpdateQuantityItemInCartDto>> UpdateAsync(string userId, int cartItemId, UpdateCartItemDto request,CancellationToken cancellationToken=default)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return Result<ResponseUpdateQuantityItemInCartDto>.NotFound("المستخدم غير موجود");
            if (user.IsBanned)
                return Result<ResponseUpdateQuantityItemInCartDto>.BadRequest("المستخدم محظور");

            var cartItem = await _cartItemRepository.GetByIdAsync(cartItemId);
            if (cartItem == null)
                return Result<ResponseUpdateQuantityItemInCartDto>.NotFound("العنصر غير موجود في السلة");

            var cart = await _cartRepository.GetByIdAsync(cartItem.CartId);
            if (cart == null)
                return Result<ResponseUpdateQuantityItemInCartDto>.NotFound("السلة غير موجودة");
            if (cart.UserId != userId)
                return Result<ResponseUpdateQuantityItemInCartDto>.BadRequest("لا يسمح للمستخدم الوصول الى هذه السلة");

            var variant = await _productVariantRepository.GetByIdAsync(cartItem.ProductVariantId);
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
}