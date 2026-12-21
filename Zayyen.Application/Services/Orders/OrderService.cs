using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.Driver;
using Zayyen.Application.Dto.Order.Request;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Application.Services.AesEncryptions;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Enums;
using Zayyen.Core.Results;

namespace Zayyen.Application.Services.Orders
{
    public class OrderService : IOrderService
    {
        private readonly UserManager<User> _userManager;
        private readonly IOrderRepository _orderRepository;
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly IAesEncryptionService _aesEncryptionService;
        // private readonly IProductSizeRepository _productSizeRepository;
        private readonly IProductVariantRepository _productVariantRepository;

        public OrderService(
            UserManager<User> userManager,
            IOrderRepository orderRepository,
            IOrderItemRepository orderItemRepository,
            IAesEncryptionService aesEncryptionService,
            IProductVariantRepository productVariantRepository)
        {
            _userManager = userManager;
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _aesEncryptionService = aesEncryptionService;
            _productVariantRepository = productVariantRepository;
        }

        public async Task<Result<List<ResponseGetOrderDto>>> GetAllOrdersAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                return Result<List<ResponseGetOrderDto>>.NotFound("مستخدم غير موجود");
            }
            if (user.IsBanned)
            {
                return Result<List<ResponseGetOrderDto>>.BadRequest("مستخدم محظور");
            }

            var orders = await _orderRepository.GetAllOrderAsync(userId);
            var res = new List<ResponseGetOrderDto>();
            if (!orders.Any())
            {
                return Result<List<ResponseGetOrderDto>>.Success(res);
            }

            // var aes = new AesEncryptionService();
            res = orders.Select(order =>
            {
                var isDelivered = order.Status == enOrderStatus.Delivered && order.FinalTotal != null;
                return new ResponseGetOrderDto
                {
                    Id = order.Id,
                    // المسلّم: اللي دفعته فعلاً. غير هيك: القطع + التوصيل
                    TotalPrice = isDelivered ? order.FinalTotal!.Value : order.TotalPrice + order.DeliveryFee,
                    DeliveryFee = order.DeliveryFee,
                    FinalTotal = order.FinalTotal,
                    AllReturned = order.AllReturned,
                    Address = _aesEncryptionService.Decrypt(order.Address),
                    Status = order.Status,
                    CreatedAt = order.CreatedAt,
                    DeliveredAt = order.DeliveredAt
                };
            }).ToList();

            return Result<List<ResponseGetOrderDto>>.Success(res);
        }

        public async Task<Result<ResponseOrderTrackingDto>> GetTrackingAsync(string userId, bool isSuperAdmin, bool isDriver, int orderId)
        {
            var tracking = await _orderRepository.GetTrackingAsync(orderId, userId, isSuperAdmin, isDriver);
            if (tracking == null)
            {
                return Result<ResponseOrderTrackingDto>.NotFound("الطلب غير موجود");
            }

            // فك تشفير العنوان (نفس الـ service المستخدم بالـ Checkout)
            if (!string.IsNullOrEmpty(tracking.Address))
            {
                try
                {
                    tracking.Address = _aesEncryptionService.Decrypt(tracking.Address);
                }
                catch
                {
                    tracking.Address = null;
                    // إذا فشل الفك، ما بنكشف النص المشفّر
                }
            }

            return Result<ResponseOrderTrackingDto>.Success(tracking);
        }

        public async Task<Result<bool>> UpdateDriverLocationAsync(string driverId, RequestUpdateDriverLocationDto r)
        {
            // تحقق من صحة الإحداثيات
            if (r.Latitude < -90 || r.Latitude > 90 || r.Longitude < -180 || r.Longitude > 180)
                return Result<bool>.BadRequest("إحداثيات غير صالحة");

            var ok = await _orderRepository.UpdateDriverLocationAsync(driverId, r.OrderId, r.Latitude, r.Longitude);
            return ok ? Result<bool>.Success(true) : Result<bool>.NotFound("الطلب غير موجود أو غير مسند لك");
        }

        public async Task<Result<bool>> AssignDriverAsync(int orderId, string driverId)
        {
            // تأكدي إنو المستخدم فعلاً بدور Driver
            var user = await _userManager.FindByIdAsync(driverId);
            if (user == null || !await _userManager.IsInRoleAsync(user, "Driver"))
                return Result<bool>.BadRequest("المستخدم ليس سائقاً");

            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null) return Result<bool>.NotFound("الطلب غير موجود");

            order.DriverId = driverId;
            await _orderRepository.SaveChangesAsync();
            return Result<bool>.Success(true);
        }

        public async Task<Result<bool>> DriverSetStatusAsync(string driverId, int orderId, enOrderStatus newStatus)
        {
            // السائق مسموح له بس هدول الانتقالين
            if (newStatus != enOrderStatus.OutOfDelivery && newStatus != enOrderStatus.Delivered)
                return Result<bool>.BadRequest("حالة غير مسموحة");

            var order = await _orderRepository.GetOrderByDriverAsync(orderId, driverId);
            if (order == null) return Result<bool>.BadRequest("الطلب غير موجود أو غير مسند لك");

            var validTransition =
                (newStatus == enOrderStatus.OutOfDelivery && order.Status == enOrderStatus.Processing) ||
                (newStatus == enOrderStatus.Delivered && order.Status == enOrderStatus.OutOfDelivery);

            if (!validTransition) return Result<bool>.BadRequest("انتقال الحالة غير صحيح");

            if (newStatus == enOrderStatus.Delivered && !order.IsPickup && order.FinalTotal == null)
                return Result<bool>.BadRequest("حدد حالة العناصر أولاً");

            order.Status = newStatus;
            if (newStatus == enOrderStatus.Delivered) order.DeliveredAt = DateTime.UtcNow;

            await _orderRepository.SaveChangesAsync();
            return Result<bool>.Success(true);
        }

        public async Task<Result<List<ResponseGetOrderDto>>> GetDriverOrdersAsync(string driverId)
        {
            var orders = await _orderRepository.GetDriverOrdersAsync(driverId);
            foreach (var o in orders)
            {
                if (!string.IsNullOrEmpty(o.Address))
                {
                    try
                    {
                        o.Address = _aesEncryptionService.Decrypt(o.Address);
                    }
                    catch
                    {
                        o.Address = null;
                    }
                }
            }

            return Result<List<ResponseGetOrderDto>>.Success(orders);
        }

        public async Task<Result<ResponseResolveItemsDto>> ResolveItemsAsync(string driverId, RequestResolveItemsDto r)
        {
            var order = await _orderRepository.GetOrderByDriverAsync(r.OrderId, driverId);
            if (order == null)
                return Result<ResponseResolveItemsDto>.NotFound("الطلب غير موجود أو غير مسند لك");
            if (order.Status != enOrderStatus.OutOfDelivery)
                return Result<ResponseResolveItemsDto>.BadRequest("الطلب ليس بحالة توصيل");
            if (order.FinalTotal != null)
                return Result<ResponseResolveItemsDto>.BadRequest("تم تحديد حالة العناصر مسبقاً");

            // لازم قرار عن كل العناصر، بدون تكرار وبدون عناصر غريبة
            var itemIds = order.Items.Select(i => i.Id).ToHashSet();
            var decisionIds = r.Items.Select(i => i.OrderItemId).ToList();
            if (decisionIds.Count != decisionIds.Distinct().Count() || !itemIds.SetEquals(decisionIds))
                return Result<ResponseResolveItemsDto>.BadRequest("لازم تحدد حالة كل العناصر مرة وحدة");

            foreach (var d in r.Items)
            {
                var item = order.Items.First(i => i.Id == d.OrderItemId);
                item.FulfillmentStatus = d.Keep ? ItemFulfillmentStatus.Kept : ItemFulfillmentStatus.Returned;
                item.ReturnedAt = d.Keep ? null : DateTime.UtcNow;
            }

            var keptTotal = order.Items
                .Where(i => i.FulfillmentStatus == ItemFulfillmentStatus.Kept)
                .Sum(i => i.Price * i.Quantity);

            order.AllReturned = order.Items.All(i => i.FulfillmentStatus == ItemFulfillmentStatus.Returned);
            order.FinalTotal = keptTotal + order.DeliveryFee;
            // الإرجاع الكلي: رسوم التوصيل فقط

            // إرجاع المخزون للعناصر المرتجعة
            foreach (var item in order.Items.Where(i => i.FulfillmentStatus == ItemFulfillmentStatus.Returned))
            {
                var stock = await _productVariantRepository.GetProductSizeByProductColorAndSizeAsync(item.ProductId, item.Color, item.Size);
                if (stock != null) stock.Quantity += item.Quantity;
            }

            await _orderRepository.SaveChangesAsync();
            return Result<ResponseResolveItemsDto>.Success(new ResponseResolveItemsDto
            {
                OrderId = order.Id,
                KeptTotal = keptTotal,
                DeliveryFee = order.DeliveryFee,
                FinalTotal = order.FinalTotal.Value,
                AllReturned = order.AllReturned
            });
        }
    }
}