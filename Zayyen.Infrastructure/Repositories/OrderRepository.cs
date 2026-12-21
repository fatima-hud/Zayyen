
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Core.Enums;
namespace Zayyen.Infrastructure.Repositories
{
    public class OrderRepository : GenericRepositoryAsync<Order>, IOrderRepository
    {
        public OrderRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<List<Order>> GetAllFilterOrdersAsync(
        enOrderStatus orderStatus, int pageNumber, int pageSize, bool? isPickup = null)
        {
            var query = _dbContext.Orders
            .AsNoTracking()
            .Include(o => o.User)
            .Include(o => o.Driver) //←جديد
            .Where(e => e.Status == orderStatus);
            if (isPickup.HasValue)
                query = query.Where(e => e.IsPickup == isPickup.Value);
            return await query
            .OrderByDescending(e => e.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        }
        public async Task<List<Order>> GetAllOrderAsync(string userId)
        {
            var orders = await _dbContext.Orders.Where(e => e.UserId == userId).OrderByDescending(e => e.CreatedAt).ToListAsync();
            return orders;
        }
        public async Task<ResponseOrderTrackingDto?> GetTrackingAsync(int orderId, string userId, bool isSuperAdmin, bool isDriver)
        {
            var query = _dbContext.Orders.AsNoTracking().Where(o => o.Id == orderId);
            if (!isSuperAdmin)
            {
                query = isDriver
                 ? query.Where(o => o.DriverId == userId) //⚠️عدّلياسمالحقلحسبمشروعك
                 : query.Where(o => o.UserId == userId);
            }
            var order = await query.Select(o => new
            {
                o.Id,
                o.Status,
                o.IsPickup,
                o.CreatedAt,
                o.DeliveredAt,
                o.DeliveryFee,
                o.Address,
                o.Latitude,
                o.Longitude,
                o.DriverLatitude,
                o.DriverLongitude
            }
            ).FirstOrDefaultAsync();
            if (order == null) return null;
            //المتاجرالموجودةبالطلب(كلمتجر=محطة)،عبرProductId
            var stops = await (
            from i in _dbContext.Orderitems.AsNoTracking()
            where i.OrderId == orderId
            join p in _dbContext.Products.AsNoTracking() on i.ProductId equals p.Id
             join s in _dbContext.Stores.AsNoTracking() on p.StoreId equals s.Id
             group i by new {
                s.Id, s.StoreName, s.Latitude, s.Longitude
            }
            into g
             select new TrackingStopDto
             {
                 StoreId = g.Key.Id,
                 StoreName = g.Key.StoreName,
                 Latitude = g.Key.Latitude,
                 Longitude = g.Key.Longitude,
                 ItemsCount = g.Sum(x => x.Quantity)
             }
            ).ToListAsync();
            return new ResponseOrderTrackingDto
            {
                OrderId = order.Id,
                Status = order.Status.ToString(),  //التحويلبالذاكرة(أضمنمنداخلالاستعلام)
                IsPickup = order.IsPickup,
                CreatedAt = order.CreatedAt,
                DeliveredAt = order.DeliveredAt,
                DeliveryFee = order.DeliveryFee,
                Address = order.Address,  //مشفّر،بيتفكبالـService
                CustomerLatitude = order.Latitude,
                CustomerLongitude = order.Longitude,
                DriverLatitude = order.DriverLatitude,
                DriverLongitude = order.DriverLongitude,
                Stops = stops,
            }
            ;
        }
        //يحدّثالموقعفقطإذاالطلبمسندلهالسائقوبحالةOutOfDelivery
        public async Task<bool> UpdateDriverLocationAsync(string driverId, int orderId, double lat, double lng)
        {
            var rows = await _dbContext.Orders
            .Where(o => o.Id == orderId
             && o.DriverId == driverId
             && o.Status == enOrderStatus.OutOfDelivery) //⚠️اسمالـenumعندك
            .ExecuteUpdateAsync(s => s
            .SetProperty(o => o.DriverLatitude, lat)
            .SetProperty(o => o.DriverLongitude, lng)
            .SetProperty(o => o.DriverLocationUpdatedAt, DateTime.UtcNow));
            return rows > 0;
        }
        public async Task<List<ResponseGetOrderDto>> GetDriverOrdersAsync(string driverId)
        {
            var since = DateTime.UtcNow.AddHours(-24);
            return await _dbContext.Orders.AsNoTracking()
            .Where(o => o.DriverId == driverId &&
            (o.Status == enOrderStatus.Processing ||
            o.Status == enOrderStatus.OutOfDelivery ||
            (o.Status == enOrderStatus.Delivered && o.DeliveredAt >= since)))
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new ResponseGetOrderDto
            {
                Id = o.Id,
                CreatedAt = o.CreatedAt,
                Address = o.Address,  
                Status = o.Status,  
                TotalPrice = o.TotalPrice,
                DeliveryFee = o.DeliveryFee,
                FinalTotal = o.FinalTotal,
                AllReturned = o.AllReturned,
                DeliveredAt = o.DeliveredAt,
                CustomerName = o.User.FirstName + "" + o.User.LastName,
                CustomerPhone = o.User.PhoneNumber,
                ItemsCount = o.Items.Sum(i => i.Quantity),
                StoreNames = o.Items.Select(i => i.Product.Store.StoreName).Distinct().ToList()
            }
            )
            .ToListAsync();
        }
        public async Task<Order?> GetOrderByDriverAsync(int orderId, string driverId)
        {
            var order = await _dbContext.Orders.Include(o => o.Items).FirstOrDefaultAsync(o => o.Id == orderId && o.DriverId == driverId);
            return order;
        }
        public async Task<bool> HasActiveOrderAsync(string userId)
        {
            return await _dbContext.Orders.AnyAsync(o => o.UserId == userId &&
            (o.Status == enOrderStatus.Processing || o.Status == enOrderStatus.OutOfDelivery));
        }
        public async Task<bool> HasActiveDeliveryOrderAsync(string userId)
        {
            return await _dbContext.Orders.AnyAsync(o => o.DriverId == userId &&
            (o.Status == enOrderStatus.Processing || o.Status == enOrderStatus.OutOfDelivery));
        }
    }
}
