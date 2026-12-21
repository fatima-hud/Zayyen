using Zayyen.Core.DtoHelping.Admin.Response;
using Zayyen.Core.Enums;
using Zayyen.Database;
using Zayyen.Application.Abstacts;
using Microsoft.EntityFrameworkCore;

namespace Zayyen.Infrastructure.Repositories
{
    public class StoreStatsRepository : IStoreStatsRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public StoreStatsRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<ResponseStoreStatsDto> GetStoreStatsAsync(int storeId, int days = 30)
        {
            // كل عناصر الطلبات يلي منتجها تابع للمتجر (مع حالة الطلب وتواريخه).
            // IgnoreQueryFilters: عشان الطلبات القديمة تنحسب حتى لو المنتج انحذف منطقياً.
            var rows = await (
                from i in _dbContext.Orderitems.IgnoreQueryFilters().AsNoTracking()
                join o in _dbContext.Orders.IgnoreQueryFilters().AsNoTracking() on i.OrderId equals o.Id
                where i.Product.StoreId == storeId
                select new
                {
                    i.OrderId,
                    i.ProductId,
                    i.Price,
                    i.Quantity,
                    i.FulfillmentStatus, // ← جديد
                    o.Status,
                    o.CreatedAt,
                    o.DeliveredAt,
                    ProductName = i.Product.Name,
                    ProductImage = i.Product.Image
                }
            ).ToListAsync();

            // المباع فعلاً: طلب مسلّم + قطعة استلمتها الزبونة (المرتجع ما بينحسب)
            var delivered = rows
                .Where(r => r.Status == enOrderStatus.Delivered
                    && r.FulfillmentStatus == ItemFulfillmentStatus.Kept) // ← جديد
                .ToList();

            var totalSales = delivered.Sum(r => r.Price * r.Quantity);
            var deliveredOrdersCount = delivered.Select(r => r.OrderId).Distinct().Count();
            var ordersCount = rows.Select(r => r.OrderId).Distinct().Count();
            var processingCount = rows
                .Where(r => r.Status == enOrderStatus.Processing)
                .Select(r => r.OrderId).Distinct().Count();

            // المبيعات يوم بيوم (آخر N يوم) حسب تاريخ التسليم
            var startDay = DateTime.UtcNow.Date.AddDays(-(days - 1));
            var salesPerDay = Enumerable.Range(0, days)
                .Select(d => startDay.AddDays(d))
                .Select(day => new SalesPerDayDto
                {
                    Date = $"{day.Day}/{day.Month}",
                    Total = delivered
                        .Where(r => (r.DeliveredAt ?? r.CreatedAt).Date == day)
                        .Sum(r => r.Price * r.Quantity)
                })
                .ToList();

            var returnedOrderIds = rows
                .Where(r => r.Status == enOrderStatus.Delivered)
                .GroupBy(r => r.OrderId)
                .Where(g => g.All(x => x.FulfillmentStatus == ItemFulfillmentStatus.Returned))
                .Select(g => g.Key)
                .ToHashSet();

            var ordersByStatus = Enum.GetValues<enOrderStatus>()
                .Select(s => new OrdersByStatusDto
                {
                    Status = s.ToString(),
                    Count = rows
                        .Where(r => r.Status == s && !(s == enOrderStatus.Delivered && returnedOrderIds.Contains(r.OrderId)))
                        .Select(r => r.OrderId).Distinct().Count()
                })
                .ToList();

            ordersByStatus.Add(new OrdersByStatusDto
            {
                Status = "Returned",
                Count = returnedOrderIds.Count
            });

            // أكتر 5 منتجات مبيعاً (حسب عدد القطع المستلمة)
            var topProducts = delivered
                .GroupBy(r => new
                {
                    r.ProductId,
                    r.ProductName,
                    r.ProductImage
                })
                .Select(g => new TopProductDto
                {
                    ProductId = g.Key.ProductId,
                    Name = g.Key.ProductName,
                    Image = g.Key.ProductImage,
                    Quantity = g.Sum(x => x.Quantity)
                })
                .OrderByDescending(p => p.Quantity)
                .Take(5)
                .ToList();

            return new ResponseStoreStatsDto
            {
                TotalSales = totalSales,
                OrdersCount = ordersCount,
                ProcessingCount = processingCount,
                AvgOrderValue = deliveredOrdersCount > 0 ? Math.Round(totalSales / deliveredOrdersCount, 2) : 0,
                SalesPerDay = salesPerDay,
                OrdersByStatus = ordersByStatus,
                TopProducts = topProducts
            };
        }
    }
}