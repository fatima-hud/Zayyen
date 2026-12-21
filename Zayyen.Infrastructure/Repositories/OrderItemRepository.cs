using Zayyen.Core.DtoHelping.Admin;
using Zayyen.Core.DtoHelping.ProductInventory;
using Zayyen.Core.Enums;
namespace Zayyen.Infrastructure.Repositories
{
    public class OrderItemRepository : GenericRepositoryAsync<OrderItem>, IOrderItemRepository
    {
        public OrderItemRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<List<OrderItem>> GetOrderItemsAsync(int orderId)
        {
            var items = await _dbContext.Orderitems
            .Include(e => e.Product).ThenInclude(e => e.Store)
            .Include(e => e.Product).ThenInclude(e => e.ProductVariants) 
            .Include(e => e.Product).ThenInclude(e => e.ProductImages)
            .IgnoreQueryFilters()
            .Where(e => e.OrderId == orderId)
            .ToListAsync();
            return items;
        }
        public async Task<List<IGrouping<int, OrderItem>>> GroupingItemsForStoresAsync(int orderId)
        {
            var res = await _dbContext.Orderitems
            .Where(e => e.OrderId == orderId)
            .Include(x => x.Product)
            .GroupBy(x => x.Product.StoreId)
            .ToListAsync();
            return res;
        }
        public async Task<List<ResponseGetOrderDetailesDto>> GetProductInventoryAsync(
        int storeId,
        DateTime startDate,
        DateTime endDate)
        {
            //1)الصفوفالمباعةفعلاً(طلبمسلّم+قطعةمستلمة)بدونأيتجميعبالـSQL
            var rows = await _dbContext.Orderitems
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(x =>
            x.Product.StoreId == storeId &&
            x.Order.CreatedAt >= startDate.Date &&
            x.Order.CreatedAt < endDate.Date.AddDays(1) &&
            x.Order.Status == enOrderStatus.Delivered &&
            x.FulfillmentStatus == ItemFulfillmentStatus.Kept)
            .Select(x => new
            {
                x.ProductId,
                x.Color,
                x.Size,
                x.ColorHexCode,
                x.Quantity,
                x.Price,
                ProductImage = x.Product.Image
            }
            )
            .ToListAsync();
            if (rows.Count == 0)
                return new List<ResponseGetOrderDetailesDto>();
            var productIds = rows.Select(r => r.ProductId).Distinct().ToList();
            //2)صورالألوانلهالمنتجات(الرئيسيةأولاً)
            var images = await _dbContext.ProductImages
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(i => productIds.Contains(i.ProductId) && !i.IsDeleted)
            .Select(i => new
            {
                i.ProductId,
                i.Color,
                i.ImageUrl,
                i.IsMain,
                i.SortOrder
            }
            )
            .ToListAsync();
            var imageLookup = images
            .GroupBy(i => (i.ProductId, i.Color))
            .ToDictionary(
            g => g.Key,
            g => g.OrderByDescending(i => i.IsMain)
            .ThenBy(i => i.SortOrder)
            .First().ImageUrl);
            //3)الكمياتالمتبقيةمنProductVariants
            var variants = await _dbContext.ProductVariants
            .IgnoreQueryFilters()
            .AsNoTracking()
            .Where(v => productIds.Contains(v.ProductId) && !v.IsDeleted)
            .Select(v => new
            {
                v.ProductId,
                v.Color,
                v.Size,
                v.Quantity
            }
            )
            .ToListAsync();
            var stockLookup = variants
            .GroupBy(v => (v.ProductId, v.Color, v.Size))
            .ToDictionary(g => g.Key, g => g.First().Quantity);
            //4)التجميعوالحساببالذاكرة
            return rows
            .GroupBy(r => new
            {
                r.ProductId,
                r.Color,
                r.Size
            }
            )
            .Select(g => new ResponseGetOrderDetailesDto
            {
                ProductId = g.Key.ProductId,
                Color = g.Key.Color,
                Size = g.Key.Size,
                ColorHexCode = g.Select(x => x.ColorHexCode).FirstOrDefault(),
                Image = imageLookup.TryGetValue((g.Key.ProductId, g.Key.Color), out var img)
                 ? img
                 : g.Select(x => x.ProductImage).FirstOrDefault(),
                NumberOfSales = g.Sum(x => x.Quantity),
                Price = g.Sum(x => x.Price * x.Quantity),
                RemainingQuantity = stockLookup.TryGetValue(
                (g.Key.ProductId, g.Key.Color, g.Key.Size), out var qty) ? qty : 0
            }
            )
            .ToList();
        }
        public async Task<List<StoreOrderRow>> GetStoreOrderRowsAsync(int storeId, DateTime? from, DateTime? to)
        {
            var query = _dbContext.Orderitems.AsNoTracking()
            .Where(i => i.Product.StoreId == storeId);
            if (from.HasValue)
                query = query.Where(i => i.Order.CreatedAt >= from.Value);
            if (to.HasValue)
                query = query.Where(i => i.Order.CreatedAt < to.Value.Date.AddDays(1));
            //شامليوم"إلى"كامل
            return await query
            .OrderByDescending(i => i.Order.CreatedAt)
            .Select(i => new StoreOrderRow
            {
                OrderId = i.OrderId,
                Status = i.Order.Status,
                CreatedAt = i.Order.CreatedAt,
                IsPickup = i.Order.IsPickup,
                ProductId = i.ProductId,
                ProductName = i.Product.Name,
                FulfillmentStatus = i.FulfillmentStatus,
                //صورةاللونيليانطلب(نفسالمنتجونفساللون)،وإذامافي→صورةالمنتج
                Image = _dbContext.ProductImages
                .Where(pi => pi.ProductId == i.ProductId
                 && !pi.IsDeleted
                 && pi.Color == i.Color)
                .OrderByDescending(pi => pi.IsMain)
                .ThenBy(pi => pi.SortOrder)
                .Select(pi => pi.ImageUrl)
                .FirstOrDefault()
                 ?? i.Product.Image,
                Color = i.Color,
                ColorHexCode = i.ColorHexCode,
                Size = i.Size.ToString(),
                Quantity = i.Quantity,
                Price = i.Price,
            }
            )
            .ToListAsync();
        }
    }
}
