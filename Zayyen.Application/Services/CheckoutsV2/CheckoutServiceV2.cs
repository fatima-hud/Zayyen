using System.Linq;
using Microsoft.AspNetCore.Identity;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.Checkout.Request;
using Zayyen.Application.Dto.Checkout.Response;
using Zayyen.Application.Dto.DeliverySettings;
using Zayyen.Application.Dto.Order.Request;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Application.Services.DeliveryFeeServices;
using Zayyen.Core.Entity;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Enums;
using Zayyen.Core.Results;

namespace Zayyen.Application.Services.CheckoutsV2
{
    public class CheckoutServiceV2 : ICheckoutServiceV2
    {
        private readonly UserManager<User> _userManager;
        private readonly ICartRepository _cartRepository;
        private readonly ICartItemRepository _cartItemRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IProductVariantRepository _productVariantRepository;
        // ← بدل الـ repositories القديمة للون والمقاس
        private readonly IAesEncryptionService _aesEncryptionService;
        private readonly IExchangeRateRepository _exchangeRateRepository;
        private readonly IDeliveryFeeService _deliveryFeeService;

        public CheckoutServiceV2(
            UserManager<User> userManager,
            ICartRepository cartRepository,
            ICartItemRepository cartItemRepository,
            IOrderRepository orderRepository,
            IOrderItemRepository orderItemRepository,
            IProductVariantRepository productVariantRepository,
            IAesEncryptionService aesEncryptionService,
            IExchangeRateRepository exchangeRateRepository,
            IDeliveryFeeService deliveryFeeService)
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
        }

        // ------------------------------------------------------------------
        // تأكيد الطلب
        // ------------------------------------------------------------------
        public async Task<Result<CheckoutDto>> CheckoutAsync(
            string userId,
            RequestAddOrderDto request,
            CancellationToken cancellationToken = default)
        {
            // التحقق من العنوان والموقع حسب طريقة الاستلام
            if (!request.IsPickup)
            {
                if (string.IsNullOrWhiteSpace(request.Address))
                    return Result<CheckoutDto>.BadRequest("العنوان مطلوب");
                if (request.Latitude == null || request.Longitude == null)
                    return Result<CheckoutDto>.BadRequest("موقع التوصيل مطلوب");
                if (request.Latitude < -90 || request.Latitude > 90 ||
                    request.Longitude < -180 || request.Longitude > 180)
                    return Result<CheckoutDto>.BadRequest("إحداثيات غير صحيحة");
            }

            var trans = await _orderRepository.BeginTransactionAsync();
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    await trans.RollbackAsync();
                    return Result<CheckoutDto>.NotFound("المستخدم غير موجود");
                }
                if (user.IsBanned)
                {
                    await trans.RollbackAsync();
                    return Result<CheckoutDto>.BadRequest("المستخدم محظور");
                }

                var cart = await _cartRepository.GetCartByUserIdAsync(userId);
                if (cart == null)
                {
                    await trans.RollbackAsync();
                    return Result<CheckoutDto>.NotFound("السلة غير موجودة");
                }

                var cartItems = await _cartItemRepository.GetCartItemsByCartIdAsync(cart.Id);
                if (cartItems.Count == 0)
                {
                    await trans.RollbackAsync();
                    return Result<CheckoutDto>.BadRequest("السلة فارغة");
                }

                // الاستلام من المتجر متاح فقط لسلة متجر واحد
                if (request.IsPickup)
                {
                    var groupedItems = await _cartItemRepository.GroupingItemsForStoresAsync(cart.Id);
                    if (groupedItems.Count() > 1)
                    {
                        await trans.RollbackAsync();
                        return Result<CheckoutDto>.BadRequest(
                            "الاستلام من المتجر متاح فقط لطلبات المتجر الواحد");
                    }
                }

                // الحصول على سعر الصرف الحالي
                var rateResult = await _exchangeRateRepository.GetLastRateAsync();
                if (rateResult == null || rateResult.UsdToSyp <= 0)
                {
                    await trans.RollbackAsync();
                    return Result<CheckoutDto>.BadRequest(
                        "سعر الصرف غير متوفر حالياً");
                }

                var rate = rateResult.UsdToSyp;

                // حساب سعر المنتجات فقط بالليرة السورية
                var totalPriceUsd = await _cartItemRepository.GetTotalPriceAsync(cart.Id);
                decimal productsTotal = Math.Round(totalPriceUsd * rate);

                // أجرة التوصيل، وتبقى صفراً عند الاستلام من المتجر
                decimal deliveryFee = 0m;
                if (!request.IsPickup)
                {
                    var feeRequest = new DeliveryFeeRequestDto
                    {
                        CustomerLat = request.Latitude!.Value,
                        CustomerLng = request.Longitude!.Value,
                        StoreIds = cartItems
                            .Select(x => x.StoreId)
                            .Distinct()
                            .ToList()
                    };

                    // إعادة حساب أجرة التوصيل من السيرفر عند تأكيد الطلب
                    var feeResult = await _deliveryFeeService.EstimateAsync(feeRequest);
                    if (!feeResult.IsSuccess || feeResult.Value == null)
                    {
                        await trans.RollbackAsync();
                        return Result<CheckoutDto>.BadRequest(
                            string.IsNullOrWhiteSpace(feeResult.Message)
                                ? "تعذر حساب أجرة التوصيل"
                                : feeResult.Message);
                    }

                    deliveryFee = feeResult.Value.Fee;
                }

                // فحص المخزون قبل إنشاء الطلب
                foreach (var item in cartItems)
                {
                    var stockItem = await _productVariantRepository.GetByIdAsync(item.ProductVariantId);
                    if (stockItem == null || stockItem.Quantity < item.Quantity)
                    {
                        await trans.RollbackAsync();
                        return Result<CheckoutDto>.BadRequest(
                            "الكمية المطلوبة أعلى من المخزون");
                    }
                }

                var plainAddress = request.IsPickup
                    ? "استلام من المتجر"
                    : request.Address.Trim();

                // إنشاء الطلب
                var order = new Order
                {
                    Address = _aesEncryptionService.Encrypt(plainAddress),
                    CreatedAt = DateTime.UtcNow,
                    Status = enOrderStatus.Processing,
                    // سعر المنتجات فقط دون أجرة التوصيل
                    TotalPrice = productsTotal,
                    // تخزين أجرة التوصيل بشكل مستقل
                    DeliveryFee = deliveryFee,
                    UserId = userId,
                    IsPickup = request.IsPickup,
                    Latitude = request.IsPickup ? null : request.Latitude,
                    Longitude = request.IsPickup ? null : request.Longitude
                };

                await _orderRepository.AddAsync(order, cancellationToken);

                // إنقاص المخزون
                foreach (var item in cartItems)
                {
                    var stockItem = await _productVariantRepository.GetByIdAsync(item.ProductVariantId);
                    stockItem.Quantity -= item.Quantity;
                }
                await _productVariantRepository.SaveChangesAsync();

                // إنشاء عناصر الطلب
                // ملاحظة: سعر العنصر يبقى سعر المنتج فقط دون أجرة التوصيل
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

                // بيانات الطلب في الاستجابة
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
                    // TotalPrice = سعر المنتجات فقط، وأجرة التوصيل منفصلة بـ DeliveryFee
                    TotalPrice = order.TotalPrice
                };

                var storeInfo = cartItems
                    .GroupBy(c => c.ProductId)
                    .ToDictionary(
                        g => g.Key,
                        g => (
                            StoreId: g.First().StoreId,
                            StoreName: g.First().StoreName
                        ));

                var imageInfo = cartItems
                    .GroupBy(c => (c.ProductId, c.Color))
                    .ToDictionary(
                        g => g.Key,
                        g => g.First().ProductImage);

                var responseOrderItems = orderItems.Select(e =>
                    new ResponseOrderItemDto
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
                    // Payment: ما في دفع إلكتروني، فبيضل null
                };

                // حذف عناصر السلة بعد نجاح إنشاء الطلب
                var cartItemIds = cartItems
                    .Select(e => e.CartItemId)
                    .ToList();

                var deleteCartItems = await _cartItemRepository.GetItemsByListIdsAsync(
                    cart.Id, cartItemIds);
                await _cartItemRepository.DeleteRangeAsync(deleteCartItems, cancellationToken);

                await trans.CommitAsync();
                return Result<CheckoutDto>.Success(res);
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result<CheckoutDto>.Failure(
                    $"خطأ داخلي: {ex.Message}|{ex.StackTrace}");
            }
        }

        // ------------------------------------------------------------------
        // إلغاء من الزبون: فقط وهو Processing
        // ------------------------------------------------------------------
        public async Task<Result<ResponseCancelOrderDto>> CancelOrderAsync(string userId, int orderId)
        {
            var trans = await _orderRepository.BeginTransactionAsync();
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCancelOrderDto>.NotFound("المستخدم غير موجود");
                }
                if (user.IsBanned)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCancelOrderDto>.BadRequest("المستخدم محظور");
                }

                var order = await _orderRepository.GetByIdAsync(orderId);
                if (order == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCancelOrderDto>.NotFound("الطلب غير موجود");
                }
                if (order.UserId != userId)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCancelOrderDto>.BadRequest("المستخدم ليس صاحب الطلب");
                }
                if (order.Status != enOrderStatus.Processing)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCancelOrderDto>.BadRequest("لا يمكن الغاء الطلب");
                }

                var orderItems = await _orderItemRepository.GetOrderItemsAsync(orderId);
                if (!orderItems.Any())
                {
                    await trans.RollbackAsync();
                    return Result<ResponseCancelOrderDto>.NotFound("لا يوجد عناصر للطلب");
                }

                // إرجاع المخزون
                foreach (var item in orderItems)
                {
                    var stockItem = await _productVariantRepository.GetProductSizeByProductColorAndSizeAsync(item.ProductId, item.Color, item.Size);
                    if (stockItem != null) stockItem.Quantity += item.Quantity;
                }

                order.Status = enOrderStatus.Cancelled;
                // نفس الـ DbContext، فهالحفظ بيحفظ المخزون وحالة الطلب معاً
                await _productVariantRepository.SaveChangesAsync();

                var responseOrder = new ResponseAddOrderDto
                {
                    Id = order.Id,
                    Address = _aesEncryptionService.Decrypt(order.Address),
                    UserId = userId,
                    FullName = user.FullName,
                    PhoneNumber = user.PhoneNumber,
                    CreatedAt = order.CreatedAt,
                    Status = order.Status,
                    DeliveryFee = order.DeliveryFee,
                    TotalPrice = order.TotalPrice
                };

                var res = new ResponseCancelOrderDto
                {
                    Order = responseOrder
                    // Payment: null
                };

                await trans.CommitAsync();
                return Result<ResponseCancelOrderDto>.Success(res);
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result<ResponseCancelOrderDto>.Failure($"خطا داخلي {ex.Message}");
            }
        }

        // ------------------------------------------------------------------
        // تغيير الحالة من السوبر أدمن (الصلاحية بتنفحص بالـ Controller)
        // ------------------------------------------------------------------
        public async Task<Result<ResponseAddOrderDto>> UpdateOrderStatusAsync(int orderId, RequestUpdateOrderStatusDto request)
        {
            var trans = await _orderRepository.BeginTransactionAsync();
            try
            {
                var order = await _orderRepository.GetByIdAsync(orderId);
                if (order == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseAddOrderDto>.NotFound("الطلب غير موجود");
                }

                // التوصيل: السائق هو اللي يبدأ ويسلّم. السوبر أدمن بس يلغي.
                // الاستلام من المتجر: تسليم أو إلغاء.
                var allowed =
                    (order.IsPickup && order.Status == enOrderStatus.Processing && request.status == enOrderStatus.Delivered) ||
                    ((order.Status == enOrderStatus.Processing || order.Status == enOrderStatus.OutOfDelivery)
                     && request.status == enOrderStatus.Cancelled);

                if (!allowed)
                {
                    await trans.RollbackAsync();
                    var msg = !order.IsPickup && request.status != enOrderStatus.Cancelled
                        ? "طلبات التوصيل بيبدأها ويسلّمها السائق بعد تحديد حالة القطع"
                        : "انتقال الحالة غير مسموح";
                    return Result<ResponseAddOrderDto>.BadRequest(msg);
                }

                // تسليم استلام من المتجر: كل القطع مستلمة، والمبلغ بدون رسوم توصيل
                if (request.status == enOrderStatus.Delivered)
                {
                    var items = await _orderItemRepository.GetOrderItemsAsync(orderId);
                    foreach (var it in items)
                        it.FulfillmentStatus = ItemFulfillmentStatus.Kept;

                    order.FinalTotal = order.TotalPrice;
                    order.AllReturned = false;
                    order.DeliveredAt = DateTime.UtcNow;
                }

                // إلغاء: رجّعي المخزون للقطع اللي لسا ما انرجّعت
                if (request.status == enOrderStatus.Cancelled)
                {
                    var orderItems = await _orderItemRepository.GetOrderItemsAsync(orderId);
                    foreach (var item in orderItems.Where(i => i.FulfillmentStatus != ItemFulfillmentStatus.Returned))
                    {
                        var stockItem = await _productVariantRepository.GetProductSizeByProductColorAndSizeAsync(item.ProductId, item.Color, item.Size);
                        if (stockItem != null) stockItem.Quantity += item.Quantity;
                    }
                }

                order.Status = request.status;
                await _productVariantRepository.SaveChangesAsync();

                await trans.CommitAsync();
                return Result<ResponseAddOrderDto>.Success(new ResponseAddOrderDto
                {
                    Id = order.Id,
                    UserId = order.UserId,
                    CreatedAt = order.CreatedAt,
                    Status = order.Status,
                    TotalPrice = order.FinalTotal ?? order.TotalPrice,
                    DeliveryFee = order.DeliveryFee,
                    FinalTotal = order.FinalTotal,
                    AllReturned = order.AllReturned
                });
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result<ResponseAddOrderDto>.Failure($"خطا داخلي {ex.Message}");
            }
        }

        public async Task<Result<DeliveryFeeResponseDto>> EstimateDeliveryFeeAsync(
            string userId,
            RequestEstimateDeliveryFeeDto request)
        {
            // التحقق من الإحداثيات
            if (request.CustomerLat < -90 || request.CustomerLat > 90 ||
                request.CustomerLng < -180 || request.CustomerLng > 180)
            {
                return Result<DeliveryFeeResponseDto>.BadRequest(
                    "إحداثيات الموقع غير صحيحة");
            }

            // جلب سلة المستخدم
            var cart = await _cartRepository.GetCartByUserIdAsync(userId);
            if (cart == null)
            {
                return Result<DeliveryFeeResponseDto>.NotFound(
                    "السلة غير موجودة");
            }

            // جلب عناصر السلة
            var cartItems = await _cartItemRepository.GetCartItemsByCartIdAsync(cart.Id);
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

            return await _deliveryFeeService.EstimateAsync(feeRequest);
        }
    }
}