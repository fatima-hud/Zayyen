using Zayyen.Core.DtoHelping.SuperAdmin;
using Zayyen.Core.Enums;
using Zayyen.Database;
using Zayyen.Application.Abstacts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Zayyen.Core.Entity;

namespace Zayyen.Infrastructure.Repositories
{
    public class SuperAdminRepository : ISuperAdminRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public SuperAdminRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<DeliverySetting?> GetDeliverySettingsAsync()
        {
            return await _dbContext.DeliverySettings.AsNoTracking().FirstOrDefaultAsync();
        }

        public async Task<DashboardStatsDto> GetDashboardStatsAsync(string range = "30d")
        {
            var dto = new DashboardStatsDto();

            // تحديد بداية الفترة ونوع التجميع
            var today = DateTime.UtcNow.Date;
            var (fromDate, byMonth) = range switch
            {
                "7d" => (today.AddDays(-6), false),
                "12m" => (new DateTime(today.Year, today.Month, 1).AddMonths(-11), true),
                _ => (today.AddDays(-29), false), // الافتراضي 30 يوم
            };

            // كل الاستعلامات بتبني على هاد بدل _dbContext.Orders
            var orders = _dbContext.Orders.Where(o => o.CreatedAt >= fromDate);

            // 1) الطلبات حسب الحالة
            var byStatus = await orders
                .GroupBy(o => o.Status)
                .Select(g => new { Key = g.Key, Count = g.Count() })
                .ToListAsync();

            dto.OrdersByStatus = byStatus
                .Select(x => new OrderStatusCountDto(x.Key.ToString(), x.Count))
                .ToList();

            var returnedAll = await orders.Where(o =>
                    o.Status == enOrderStatus.Delivered
                    && o.AllReturned)
                .CountAsync();

            dto.OrdersByStatus = dto.OrdersByStatus
                .Select(x => x.Status == "Delivered"
                    ? new OrderStatusCountDto(x.Status, x.Count - returnedAll)
                    : x)
                .ToList();

            dto.OrdersByStatus.Add(new OrderStatusCountDto("Returned", returnedAll));

            // 2) توصيل مقابل استلام
            var byType = await orders
                .GroupBy(o => o.IsPickup) // ⚠️ تأكدي من حقل طريقة الاستلام
                .Select(g => new { IsPickup = g.Key, Count = g.Count() })
                .ToListAsync();

            dto.PickupVsDelivery = new List<DeliveryTypeCountDto>
            {
                new("delivery", byType.FirstOrDefault(x => !x.IsPickup)?.Count ?? 0),
                new("pickup", byType.FirstOrDefault(x => x.IsPickup)?.Count ?? 0),
            };

            // 3) مبيعات كل متجر (بنود الطلبات المسلّمة ضمن الفترة)
            // 3) مبيعات كل متجر
            var salesRaw = await _dbContext.Orderitems
                .Where(i => i.Order.Status == enOrderStatus.Delivered
                    && i.FulfillmentStatus == ItemFulfillmentStatus.Kept // ← جديد
                    && i.Order.CreatedAt >= fromDate)
                .GroupBy(i => new { i.Product.StoreId, i.Product.Store.StoreName })
                .Select(g => new
                {
                    g.Key.StoreName,
                    Total = g.Sum(i => i.Price * i.Quantity),
                    OrdersCount = g.Select(i => i.OrderId).Distinct().Count()
                })
                .ToListAsync();

            dto.SalesByStore = salesRaw
                .OrderByDescending(x => x.Total)
                .Select(x => new StoreSalesDto(x.StoreName, x.Total, x.OrdersCount))
                .ToList();

            // 4) الطلبات عبر الزمن (يومي أو شهري حسب الفترة)
            if (byMonth)
            {
                var perMonth = await orders
                    .Where(o => o.Status == enOrderStatus.Delivered && !o.AllReturned)
                    .GroupBy(o => new { o.CreatedAt.Year, o.CreatedAt.Month })
                    .Select(g => new { g.Key.Year, g.Key.Month, Count = g.Count() })
                    .ToListAsync();

                dto.OrdersPerDay = Enumerable.Range(0, 12)
                    .Select(i => fromDate.AddMonths(i))
                    .Select(d => new OrdersPerDayDto(
                        d.ToString("MM/yyyy"),
                        perMonth.FirstOrDefault(x => x.Year == d.Year && x.Month == d.Month)?.Count ?? 0))
                    .ToList();
            }
            else
            {
                var perDay = await orders
                    .Where(o => o.Status == enOrderStatus.Delivered && !o.AllReturned)
                    .GroupBy(o => o.CreatedAt.Date)
                    .Select(g => new { Day = g.Key, Count = g.Count() })
                    .ToListAsync();

                var daysCount = (today - fromDate).Days + 1;
                dto.OrdersPerDay = Enumerable.Range(0, daysCount)
                    .Select(i => fromDate.AddDays(i))
                    .Select(d => new OrdersPerDayDto(
                        d.ToString("dd/MM"),
                        perDay.FirstOrDefault(x => x.Day == d)?.Count ?? 0))
                    .ToList();
            }

            var deliveredItems = _dbContext.Orderitems
                .Where(i => i.Order.Status == enOrderStatus.Delivered && i.Order.CreatedAt >= fromDate);

            var totalQty = await deliveredItems.SumAsync(i => (int?)i.Quantity) ?? 0;
            var returnedQty = await deliveredItems
                .Where(i => i.FulfillmentStatus == ItemFulfillmentStatus.Returned)
                .SumAsync(i => (int?)i.Quantity) ?? 0;

            dto.ReturnRate = totalQty == 0 ? 0 : Math.Round(returnedQty * 100.0 / totalQty, 1);

            return dto;
        }
    }
}