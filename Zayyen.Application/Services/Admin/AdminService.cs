using Microsoft.AspNetCore.Identity;
using Zayyen.Application.Abstacts;
using Zayyen.Core.DtoHelping.Admin;
using Zayyen.Core.DtoHelping.Admin.Response;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Enums;
using Zayyen.Core.Results;

namespace Zayyen.Application.Services.Admin
{
    public class AdminService : IAdminService
    {
        private readonly UserManager<User> _userManager;
        private readonly IRoleRepository _roleRepository;
        private readonly IStoreRepository _storeRepository;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IProductRepository _productRepository;
        private readonly IStoreStatsRepository _storeStatsRepository;
        private readonly IOrderItemRepository _orderItemRepository;

        public AdminService(
            UserManager<User> userManager,
            IRoleRepository roleRepository,
            IStoreRepository storeRepository,
            RoleManager<IdentityRole> roleManager,
            IProductRepository productRepository,
            IStoreStatsRepository storeStatsRepository,
            IOrderItemRepository orderItemRepository)
        {
            _userManager = userManager;
            _roleRepository = roleRepository;
            _storeRepository = storeRepository;
            _roleManager = roleManager;
            _productRepository = productRepository;
            _storeStatsRepository = storeStatsRepository;
            _orderItemRepository = orderItemRepository;
        }

        public async Task<Result<ResponseDashboardAnalyticsDto>> GetDashboardAnalyticsAsync(string adminId, DateTime? fromDate, DateTime? endDate)
        {
            var admin = await _userManager.FindByIdAsync(adminId);
            if (admin == null || admin.IsDeleted)
            {
                return Result<ResponseDashboardAnalyticsDto>.NotFound("الادمن غير موجود");
            }

            var store = await _storeRepository.GetStoreByAdminAsync(adminId);
            if (store == null)
            {
                return Result<ResponseDashboardAnalyticsDto>.NotFound("المتجر غير موجود");
            }

            fromDate ??= DateTime.UtcNow.AddMonths(-1);
            endDate ??= DateTime.UtcNow;

            var ret = await _productRepository.GetDashboardAnalyticsAsync(store.Id, fromDate.Value, endDate.Value);
            return Result<ResponseDashboardAnalyticsDto>.Success(ret);
        }

        public async Task<Result<ResponseDashboardSummaryDto>> GetDashboardSummaryAsync(string adminId)
        {
            var admin = await _userManager.FindByIdAsync(adminId);
            if (admin == null || admin.IsDeleted)
            {
                return Result<ResponseDashboardSummaryDto>.NotFound("الادمن غير موجود");
            }

            var store = await _storeRepository.GetStoreByAdminAsync(adminId);
            if (store == null)
            {
                return Result<ResponseDashboardSummaryDto>.NotFound("المتجر غير موجود");
            }

            var ret = await _productRepository.GetDashboardSummaryAsync(store.Id);
            return Result<ResponseDashboardSummaryDto>.Success(ret);
        }

        public async Task<Result<ResponseStoreStatsDto>> GetStoreStatsAsync(string adminId)
        {
            var admin = await _userManager.FindByIdAsync(adminId);
            if (admin == null || admin.IsDeleted)
            {
                return Result<ResponseStoreStatsDto>.NotFound("الادمن غير موجود");
            }

            var store = await _storeRepository.GetStoreByAdminAsync(adminId);
            if (store == null)
            {
                return Result<ResponseStoreStatsDto>.NotFound("المتجر غير موجود");
            }

            var result = await _storeStatsRepository.GetStoreStatsAsync(store.Id);
            return Result<ResponseStoreStatsDto>.Success(result);
        }

      

        public async Task<Result<ResponseStoreOrdersDto>> GetStoreOrdersAsync(string adminId, DateTime? from, DateTime? to)
        {
            try
            {
                var admin = await _userManager.FindByIdAsync(adminId);
                if (admin == null || admin.IsDeleted)
                {
                    return Result<ResponseStoreOrdersDto>.NotFound("الادمن غير موجود");
                }

                var store = await _storeRepository.GetStoreByAdminAsync(adminId);
                if (store == null)
                {
                    return Result<ResponseStoreOrdersDto>.NotFound("المتجر غير موجود");
                }

                if (from.HasValue && to.HasValue && from > to)
                    return Result<ResponseStoreOrdersDto>.BadRequest("تاريخ البداية أكبر من تاريخ النهاية");

                var rows = await _orderItemRepository.GetStoreOrderRowsAsync(store.Id, from, to);

                var orders = rows
                    .GroupBy(r => r.OrderId)
                    .Select(g =>
                    {
                        var first = g.First();
                        var isDelivered = first.Status == enOrderStatus.Delivered;

                        var items = g.Select(r => new StoreOrderItemDto
                        {
                            ProductId = r.ProductId,
                            ProductName = r.ProductName,
                            Image = r.Image,
                            Color = r.Color,
                            ColorHexCode = r.ColorHexCode,
                            Size = r.Size,
                            Quantity = r.Quantity,
                            Price = r.Price,
                            LineTotal = r.Price * r.Quantity,
                            FulfillmentStatus = r.FulfillmentStatus
                        }).ToList();

                        // طلب مسلّم وكل قطعة المتجر مرتجعة
                        var allReturned = isDelivered &&
                            g.All(r => r.FulfillmentStatus == ItemFulfillmentStatus.Returned);

                        // المسلّم: بس القطع المستلمة بتنحسب
                        var total = isDelivered
                            ? g.Where(r => r.FulfillmentStatus == ItemFulfillmentStatus.Kept).Sum(r => r.Price * r.Quantity)
                            : items.Sum(x => x.LineTotal);

                        return new
                        {
                            Status = first.Status,
                            AllReturned = allReturned,
                            Dto = new StoreOrderDto
                            {
                                Id = g.Key,
                                Status = allReturned ? "Returned" : first.Status.ToString(),
                                CreatedAt = first.CreatedAt,
                                IsPickup = first.IsPickup,
                                Items = items,
                                TotalPrice = total
                            }
                        };
                    })
                    .ToList();

                List<StoreOrderDto> Pick(enOrderStatus s) =>
                    orders.Where(o => o.Status == s && !o.AllReturned)
                        .Select(o => o.Dto)
                        .OrderByDescending(o => o.CreatedAt)
                        .ToList();

                var returned = orders.Where(o => o.AllReturned)
                    .Select(o => o.Dto)
                    .OrderByDescending(o => o.CreatedAt)
                    .ToList();

                // الملخص: بدون الملغي وبدون المرتجع الكلي
                var valid = orders
                    .Where(o => o.Status != enOrderStatus.Cancelled && !o.AllReturned)
                    .Select(o => o.Dto)
                    .ToList();

                var sales = valid.Sum(o => o.TotalPrice);

                var res = new ResponseStoreOrdersDto
                {
                    Processing = Pick(enOrderStatus.Processing),
                    OutOfDelivery = Pick(enOrderStatus.OutOfDelivery),
                    Delivered = Pick(enOrderStatus.Delivered),
                    Cancelled = Pick(enOrderStatus.Cancelled),
                    Returned = returned,
                    Summary = new StoreOrdersSummaryDto
                    {
                        OrdersCount = valid.Count,
                        TotalSales = sales,
                        AverageOrder = valid.Count > 0 ? Math.Round(sales / valid.Count) : 0,
                        ReturnedCount = returned.Count
                    }
                };

                return Result<ResponseStoreOrdersDto>.Success(res);
            }
            catch (Exception ex)
            {
                return Result<ResponseStoreOrdersDto>.Failure($"خطا داخلي {ex.Message}");
            }
        }
    }
}