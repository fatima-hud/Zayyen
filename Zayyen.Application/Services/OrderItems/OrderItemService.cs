using Microsoft.AspNetCore.Identity;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Core.DtoHelping.ProductInventory;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Results;
using static System.Net.Mime.MediaTypeNames;

namespace Zayyen.Application.Services.OrderItems
{
    public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepository _orderItemRepository;
        private readonly UserManager<User> _userManager;
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUserRepository _userRepository;
        private readonly IStoreRepository _storeRepository;

        public OrderItemService(
            IOrderItemRepository orderItemRepository,
            UserManager<User> userManager,
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            IUserRepository userRepository,
            IStoreRepository storeRepository)
        {
            _orderItemRepository = orderItemRepository;
            _userManager = userManager;
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;
            _storeRepository = storeRepository;
        }

        public async Task<Result<List<ResponseOrderItemDto>>> GetOrderDetails(string userId, int orderId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                return Result<List<ResponseOrderItemDto>>.NotFound("مستخدم غير موجود");
            }
            if (user.IsBanned)
            {
                return Result<List<ResponseOrderItemDto>>.BadRequest("مستخدم محظور");
            }

            var order = await _orderRepository.GetByIdAsync(orderId);
            if (order == null)
            {
                return Result<List<ResponseOrderItemDto>>.NotFound("الطلب غير موجود");
            }

            var userRoles = await _userManager.GetRolesAsync(user);
            var isSuperAdmin = userRoles.Contains("SuperAdmin");
            var isAssignedDriver = userRoles.Contains("Driver") && order.DriverId == userId;

            if (order.UserId != userId && !isSuperAdmin && !isAssignedDriver)
            {
                return Result<List<ResponseOrderItemDto>>.BadRequest("غير مصرح لك الوصول لهذا الطلب");
            }

            var orderItems = await _orderItemRepository.GetOrderItemsAsync(orderId);
            var ret = orderItems.Select(e => new ResponseOrderItemDto
            {
                Id = e.Id,
                UserId = order.UserId,
                OrderId = orderId,
                StoreId = e.Product.StoreId,
                StoreName = e.Product.Store?.StoreName ?? "المتجر غير متوفر",
                ProductId = e.ProductId,
                Quantity = e.Quantity,
                Price = e.Price,
                Color = e.Color,
                ColorHex = e.ColorHexCode,
                Size = e.Size,
                Image = e.Product.ProductImages
                    .Where(c => c.Color == e.Color && !c.IsDeleted)
                    .OrderByDescending(c => c.IsMain)
                    .ThenBy(c => c.SortOrder)
                    .Select(c => c.ImageUrl)
                    .FirstOrDefault()
                    ?? e.Product.Image,
                FulfillmentStatus = e.FulfillmentStatus,
            }).ToList();

            return Result<List<ResponseOrderItemDto>>.Success(ret);
        }

        public async Task<Result<List<ResponseGetOrderDetailesDto>>> GetProductInventoryAsync(string userId, DateTime? startDate, DateTime? endDate)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                return Result<List<ResponseGetOrderDetailesDto>>.NotFound("مستخدم غير موجود");
            }
            if (user.IsBanned)
            {
                return Result<List<ResponseGetOrderDetailesDto>>.BadRequest("مستخدم محظور");
            }

            var store = await _storeRepository.GetStoreByAdminAsync(userId);
            if (store == null)
            {
                return Result<List<ResponseGetOrderDetailesDto>>.NotFound("المتجر غير موجود");
            }

            if (!startDate.HasValue || !endDate.HasValue)
            {
                return Result<List<ResponseGetOrderDetailesDto>>
                    .BadRequest("تاريخ غير صالح");
            }

            if (startDate > endDate)
            {
                return Result<List<ResponseGetOrderDetailesDto>>.BadRequest("يجب ان يكون تاريخ بداية الجرد اصغر من تاريخ النهاية");
            }

            var res = await _orderItemRepository.GetProductInventoryAsync(store.Id, startDate.Value, endDate.Value);
            if (res == null)
            {
                return Result<List<ResponseGetOrderDetailesDto>>.NotFound("لا يوجد مبيعات في هذا المتجر خلال الفترة المحددة");
            }

            return Result<List<ResponseGetOrderDetailesDto>>.Success(res);
        }
    }
}