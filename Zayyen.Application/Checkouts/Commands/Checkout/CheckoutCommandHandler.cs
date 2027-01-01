using Zayyen.Application.Dto.Checkout.Response;
using Zayyen.Application.Dto.DeliverySettings;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.DeliveryFeeServices;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Checkouts.Commands.Checkout
{
    public class CheckoutCommandHandler : IRequestHandler<CheckoutCommand, Result<CheckoutDto>>
    {
        private readonly UserManager<User> _userManager;
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IProductVariantRepository _productVariantRepository;
        private readonly IAesEncryptionService _aesEncryptionService;
        private readonly IExchangeRateRepository _exchangeRateRepository;
        private readonly IDeliveryFeeService _deliveryFeeService;
        private readonly ICurrentUserService _currentUserService;

        public CheckoutCommandHandler(UserManager<User> userManager, ICartRepository cartRepository, ICartItemRepository cartItemRepository, IOrderRepository orderRepository, IOrderItemRepository orderItemRepository, IProductVariantRepository productVariantRepository, IAesEncryptionService aesEncryptionService, IExchangeRateRepository exchangeRateRepository, IDeliveryFeeService deliveryFeeService, ICurrentUserService currentUserService)
        {
            _userManager = userManager;
            _cartRepository = cartRepository;
            _cartItemRepository = cartItemRepository;
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _productVariantRepository = productVariantRepository;
            _aesEncryptionService = aesEncryptionService;
            _exchangeRateRepository = exchangeRateRepository;
            _deliveryFeeService = deliveryFeeService;
            _currentUserService = currentUserService;
        }

        public async Task<Result<CheckoutDto>> Handle(CheckoutCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (string.IsNullOrEmpty(userId))
            {
                return Result<CheckoutDto>.UnAuthorized("User not authenticated");
            }

            var trans = await _orderRepository.BeginTransactionAsync();
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    await trans.RollbackAsync(cancellationToken);
                    return Result<CheckoutDto>.NotFound("المستخدم غير موجود");
                }

                if (user.IsBanned)
                {
                    await trans.RollbackAsync(cancellationToken);
                    return Result<CheckoutDto>.BadRequest("المستخدم محظور");
                }

                var cart = await _cartRepository.GetCartByUserIdAsync(userId, cancellationToken);
                if (cart == null)
                {
                    await trans.RollbackAsync(cancellationToken);
                    return Result<CheckoutDto>.NotFound("السلة غير موجودة");
                }

                var cartItems = await _cartItemRepository.GetCartItemsByCartIdAsync(cart.Id, cancellationToken);
                if (cartItems.Count == 0)
                {
                    await trans.RollbackAsync(cancellationToken);
                    return Result<CheckoutDto>.BadRequest("السلة فارغة");
                }

                if (request.IsPickup)
                {
                    var groupedItems = await _cartItemRepository.GroupingItemsForStoresAsync(cart.Id, cancellationToken);
                    if (groupedItems.Count() > 1)
                    {
                        await trans.RollbackAsync(cancellationToken);
                        return Result<CheckoutDto>.BadRequest("الاستلام من المتجر متاح فقط لطلبات المتجر الواحد");
                    }
                }

                var rateResult = await _exchangeRateRepository.GetLastRateAsync(cancellationToken);
                if (rateResult == null || rateResult.UsdToSyp <= 0)
                {
                    await trans.RollbackAsync(cancellationToken);
                    return Result<CheckoutDto>.BadRequest("سعر الصرف غير متوفر حالياً");
                }

                var rate = rateResult.UsdToSyp;

                var totalPriceUsd = await _cartItemRepository.GetTotalPriceAsync(cart.Id, cancellationToken);
                decimal productsTotal = Math.Round(totalPriceUsd * rate);

                decimal deliveryFee = 0m;
                if (!request.IsPickup)
                {
                    var feeRequest = new DeliveryFeeRequestDto
                    {
                        CustomerLat = request.Latitude!.Value,
                        CustomerLng = request.Longitude!.Value,
                        StoreIds = cartItems.Select(x => x.StoreId).Distinct().ToList()
                    };

                    var feeResult = await _deliveryFeeService.EstimateAsync(feeRequest, cancellationToken);
                    if (!feeResult.IsSuccess || feeResult.Value == null)
                    {
                        await trans.RollbackAsync(cancellationToken);
                        return Result<CheckoutDto>.BadRequest(string.IsNullOrWhiteSpace(feeResult.Message) ? "تعذر حساب أجرة التوصيل" : feeResult.Message);
                    }

                    deliveryFee = feeResult.Value.Fee;
                }

                foreach (var item in cartItems)
                {
                    var stockItem = await _productVariantRepository.GetByIdAsync(item.ProductVariantId, cancellationToken);
                    if (stockItem == null || stockItem.Quantity < item.Quantity)
                    {
                        await trans.RollbackAsync(cancellationToken);
                        return Result<CheckoutDto>.BadRequest("الكمية المطلوبة أعلى من المخزون");
                    }
                }

                var plainAddress = request.IsPickup ? "استلام من المتجر" : request.Address.Trim();

                var order = new Order
                {
                    Address = _aesEncryptionService.Encrypt(plainAddress),
                    CreatedAt = DateTime.UtcNow,
                    Status = enOrderStatus.Processing,
                    TotalPrice = productsTotal,
                    DeliveryFee = deliveryFee,
                    UserId = userId,
                    IsPickup = request.IsPickup,
                    Latitude = request.IsPickup ? null : request.Latitude,
                    Longitude = request.IsPickup ? null : request.Longitude
                };

                await _orderRepository.AddAsync(order, cancellationToken);

                foreach (var item in cartItems)
                {
                    var stockItem = await _productVariantRepository.GetByIdAsync(item.ProductVariantId, cancellationToken);
                    stockItem.Quantity -= item.Quantity;
                }

                await _productVariantRepository.SaveChangesAsync();

                var orderItems = cartItems.Select(e => new OrderItem
                {
                    ProductId = e.ProductId,
                    Color = e.Color,
                    Size = e.Size,
                    ColorHexCode = e.ColorHexCode,
                    Price = Math.Round((e.PriceAfterDiscount ?? e.Price) * rate),
                    OrderId = order.Id,
                    Quantity = e.Quantity
                }).ToList();

                await _orderItemRepository.AddRangeAsync(orderItems, cancellationToken);

                var responseOrder = new ResponseAddOrderDto
                {
                    Id = order.Id,
                    Address = plainAddress,
                    UserId = userId,
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    CreatedAt = order.CreatedAt,
                    Status = order.Status,
                    DeliveryFee = order.DeliveryFee,
                    TotalPrice = order.TotalPrice
                };

                var storeInfo = cartItems.GroupBy(c => c.ProductId).ToDictionary(g => g.Key, g => (StoreId: g.First().StoreId, StoreName: g.First().StoreName));

                var imageInfo = cartItems.GroupBy(c => (c.ProductId, c.Color)).ToDictionary(g => g.Key, g => g.First().ProductImage);

                var responseOrderItems = orderItems.Select(e => new ResponseOrderItemDto
                {
                    Id = e.Id,
                    UserId = userId,
                    ProductId = e.ProductId,
                    Price = e.Price,
                    StoreId = storeInfo[e.ProductId].StoreId,
                    StoreName = storeInfo[e.ProductId].StoreName,
                    Quantity = e.Quantity,
                    Color = e.Color,
                    Size = e.Size,
                    ColorHex = e.ColorHexCode,
                    OrderId = e.OrderId,
                    Image = imageInfo[(e.ProductId, e.Color)]
                }).ToList();

                var res = new CheckoutDto
                {
                    Order = responseOrder,
                    Items = responseOrderItems
                };

                var cartItemIds = cartItems.Select(e => e.CartItemId).ToList();

                var deleteCartItems = await _cartItemRepository.GetItemsByListIdsAsync(cart.Id, cartItemIds, cancellationToken);
                await _cartItemRepository.DeleteRangeAsync(deleteCartItems, cancellationToken);

                await trans.CommitAsync(cancellationToken);
                return Result<CheckoutDto>.Success(res);
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);
                return Result<CheckoutDto>.Failure($"خطأ داخلي: {ex.Message}|{ex.StackTrace}");
            }
        }
    }
}