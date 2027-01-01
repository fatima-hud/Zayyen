using Microsoft.EntityFrameworkCore;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.Admin.Response;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Enums;
using Zayyen.Database;

namespace Zayyen.Infrastructure.Repositories
{
    public class ProductRepository : GenericRepositoryAsync<Product>, IProductRepository
    {
        public ProductRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        private static readonly Dictionary<string, enType> TypeAliases = new(StringComparer.OrdinalIgnoreCase)
        {
            ["بنطال"] = enType.Pants,
            ["تنورة"] = enType.Skirt,
            ["فستان"] = enType.Dress,
            ["قميص"] = enType.Shirt,
            ["تيشيرت"] = enType.T_shirt,
            ["حذاء"] = enType.Shoes,
            ["أحذية"] = enType.Shoes,
            ["جاكيت"] = enType.Jacket,
        };

        public async Task<List<ResponseGetDiscountProductDto>> FilterAsync(
            enType? Type,
            string? Color,
            enSize? Size,
            decimal? minPrice,
            decimal? maxPrice,
            CancellationToken cancellationToken)
        {
            var now = DateTime.UtcNow;
            IQueryable<Product> query = _dbContext.Products
                .Include(p => p.ProductVariants);
         
            if (Type.HasValue)
                query = query.Where(p => p.Type == Type.Value);
            // Color
            if (!string.IsNullOrEmpty(Color))
                query = query.Where(p =>
                    p.ProductVariants.Any(v => !v.IsDeleted && v.Color == Color));
            // Size
            if (Size.HasValue)
                query = query.Where(p =>
                    p.ProductVariants.Any(v => !v.IsDeleted && v.Size == Size.Value));
            // MinPrice
            if (minPrice.HasValue)
            {
                query = query.Where(p =>
                    (
                        p.DiscountPercentage.HasValue &&
                        p.DiscountPercentage.Value > 0 &&
                        p.DiscountStartDate <= now &&
                        p.DiscountEndDate >= now
                            ? p.Price - (p.Price * p.DiscountPercentage.Value / 100m)
                            : p.Price
                    ) >= minPrice.Value);
            }
            // MaxPrice
            if (maxPrice.HasValue)
            {
                query = query.Where(p =>
                    (
                        p.DiscountPercentage.HasValue &&
                        p.DiscountPercentage.Value > 0 &&
                        p.DiscountStartDate <= now &&
                        p.DiscountEndDate >= now
                            ? p.Price - (p.Price * p.DiscountPercentage.Value / 100m)
                            : p.Price
                    ) <= maxPrice.Value);
            }

            var products = await query
                .Select(p => new ResponseGetDiscountProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    StoreId = p.StoreId,
                    Price = p.Price,
                    DiscountPercentage = p.DiscountPercentage,
                    DiscountStartDate = p.DiscountStartDate,
                    DiscountEndDate = p.DiscountEndDate,
                    PriceAfterDiscount =
                        p.DiscountPercentage.HasValue &&
                        p.DiscountPercentage.Value > 0 &&
                        p.DiscountStartDate <= now &&
                        p.DiscountEndDate >= now
                            ? p.Price - (p.Price * p.DiscountPercentage.Value / 100m)
                            : p.Price,
                    // صورة اللون المختار (الرئيسية أولاً) من ProductImages، وإلا صورة المنتج
                    Image = string.IsNullOrEmpty(Color)
                        ? p.Image
                        : p.ProductImages
                            .Where(i => !i.IsDeleted && i.Color == Color)
                            .OrderByDescending(i => i.IsMain)
                            .ThenBy(i => i.SortOrder)
                            .Select(i => i.ImageUrl)
                            .FirstOrDefault() ?? p.Image
                })
                .ToListAsync(cancellationToken);

            return products;
        }

   
        public async Task<bool> IsProductHasSizeAsync(int productId, string color, enSize size)
        {
            return await _dbContext.ProductVariants.AnyAsync(v =>
                v.ProductId == productId &&
                !v.IsDeleted &&
                v.Color.ToLower() == color.ToLower() &&
                v.Size == size);
        }

        public async Task<bool> IsProductHasColorAsync(int productId, string Color)
        {
            return await _dbContext.ProductVariants.AnyAsync(v =>
                v.ProductId == productId &&
                !v.IsDeleted &&
                v.Color.ToLower() == Color.ToLower());
        }

        public async Task<double> GetRatingAsync(int productId,CancellationToken cancellationToken)
        {
            var ratings = await _dbContext.Ratings
                .Where(e => e.ProductId == productId && e.RatingValue.HasValue)
                .Select(e => e.RatingValue.Value)
                .ToListAsync(cancellationToken);
            if (ratings.Count == 0)
                return 0;
            return ratings.Average();
        }

        public async Task<Store> GetStoreByProductIdAsync(int ProductId)
        {
            var res = await _dbContext.Products.Include(e => e.Store)
                .Where(e => e.Id == ProductId)
                .Select(e => e.Store)
                .FirstOrDefaultAsync();
            return res;
        }

        public async Task<List<Product>> GetAllProductByStoreAsync(int storeId)
        {
            var res = await _dbContext.Products.Where(e => e.StoreId == storeId).ToListAsync();
            return res;
        }

        public async Task<List<Product>> GetAllDiscountProductsByStoreAsync(int storeId, CancellationToken cancellationToken)
        {
            var dayDate = DateTime.UtcNow;
            var res = await _dbContext.Products
                .Where(e => e.StoreId == storeId && e.DiscountPercentage > 0 && e.DiscountStartDate <= dayDate && e.DiscountEndDate > dayDate)
                .ToListAsync(cancellationToken);
            return res;
        }

        public async Task<List<Product>> GetAllDiscountProductsAsync(CancellationToken cancellationToken)
        {
            var dayDate = DateTime.UtcNow;
            var res = await _dbContext.Products
                .Include(p => p.Store)
                .Where(e => e.DiscountPercentage > 0 && e.DiscountStartDate <= dayDate && e.DiscountEndDate > dayDate)
                .ToListAsync(cancellationToken);
            return res;
        }

        public async Task<ResponseProductDashboardDto> GetProductDashboardsAsync(
     int storeId,
     int pageNumber,
     int pageSize)
        {
            var now = DateTime.UtcNow;

            var productsCount = await _dbContext.Products
                .AsNoTracking()
                .Where(p => p.StoreId == storeId)
                .CountAsync();

            // 1. جلب المنتجات مع الـ Variants
            var rows = await _dbContext.Products
                .AsNoTracking()
                .Where(p => p.StoreId == storeId)
                .OrderByDescending(p => p.Id)
                .Skip(pageSize * (pageNumber - 1))
                .Take(pageSize)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.CategoryId,
                    p.Description,
                    p.Price,
                    p.DiscountPercentage,
                    p.DiscountStartDate,
                    p.DiscountEndDate,

                    PriceAfterDiscount =
                        p.DiscountPercentage.HasValue &&
                        p.DiscountPercentage.Value > 0 &&
                        p.DiscountStartDate <= now &&
                        p.DiscountEndDate >= now
                            ? p.Price - (p.Price * p.DiscountPercentage.Value / 100m)
                            : p.Price,

                    RatingValue =
                        p.Ratings.Any(r => r.RatingValue.HasValue)
                            ? p.Ratings
                                .Where(r => r.RatingValue.HasValue)
                                .Average(r => r.RatingValue!.Value)
                            : 0,

                    p.Image,

                    Variants = p.ProductVariants
                        .Where(v => !v.IsDeleted)
                        .Select(v => new
                        {
                            v.Id,
                            v.Color,
                            v.ColorHexCode,
                            v.Size,
                            v.Quantity
                        })
                        .ToList(),

                    SoldCount = p.OrderItems
                        .Where(o =>
                            o.Order.Status == enOrderStatus.Delivered &&
                            o.FulfillmentStatus == ItemFulfillmentStatus.Kept)
                        .Sum(o => o.Quantity),

                    SoldTotalPrice = p.OrderItems
                        .Where(o =>
                            o.Order.Status == enOrderStatus.Delivered &&
                            o.FulfillmentStatus == ItemFulfillmentStatus.Kept)
                        .Sum(o => o.Price * o.Quantity)
                })
                .ToListAsync();

            // 2. جلب الصور الرئيسية
            var productIds = rows.Select(r => r.Id).ToList();

            var mainImageIds = await _dbContext.ProductImages
                .AsNoTracking()
                .Where(i =>
                    productIds.Contains(i.ProductId) &&
                    !i.IsDeleted &&
                    i.IsMain)
                .Select(i => new
                {
                    i.Id,
                    i.ProductId,
                    i.Color
                })
                .ToListAsync();

            // 3. تجميع الـ Variants حسب اللون
            var products = rows.Select(r => new ResponseGetProductsByAdminDto
            {
                Id = r.Id,
                Name = r.Name,
                CategoryId = r.CategoryId,
                Description = r.Description,
                Price = r.Price,
                DiscountPercentage = r.DiscountPercentage,
                DiscountStartDate = r.DiscountStartDate,
                DiscountEndDate = r.DiscountEndDate,
                PriceAfterDiscount = r.PriceAfterDiscount,
                RatingValue = r.RatingValue,
                Image = r.Image,

                Colors = r.Variants
                    .GroupBy(v => new
                    {
                        Color = v.Color.Trim().ToLower(),
                        v.ColorHexCode
                    })
                    .Select(g => new ResponseGetAllColorByAdminDto
                    {
                        ProductImageId = mainImageIds
                            .FirstOrDefault(m =>
                                m.ProductId == r.Id &&
                                m.Color != null &&
                                m.Color.Trim().ToLower() == g.Key.Color)?.Id
                            ?? g.Min(v => v.Id),

                        Color = g.First().Color,
                        ColorHexCode = g.Key.ColorHexCode,

                        Sizes = g.Select(v => new ResponseGetAllSizeByAdminDto
                        {
                            ProductVariantId = v.Id,
                            Size = v.Size,
                            IsFoundProduct = v.Quantity > 0,
                            Quantity = v.Quantity
                        }).ToList()
                    })
                    .ToList(),

                SoldCount = r.SoldCount,
                SoldTotalPrice = r.SoldTotalPrice,
                TotalStock = r.Variants.Sum(v => v.Quantity)

            }).ToList();

            return new ResponseProductDashboardDto
            {
                Products = products,
                TotalProductsCount = productsCount
            };
        }

        public async Task<ResponseDashboardSummaryDto> GetDashboardSummaryAsync(int storeId)
        {
            var products = await _dbContext.Products.AsNoTracking().Where(p => p.StoreId == storeId).CountAsync();
            var followers = await _dbContext.StoreFollowers.AsNoTracking().Where(f => f.StoreId == storeId && f.IsFollow).CountAsync();
            return new ResponseDashboardSummaryDto
            {
                ProductsCount = products,
                FollowersCount = followers,
            };
        }

        public async Task<ResponseDashboardAnalyticsDto> GetDashboardAnalyticsAsync(
            int storeId,
            DateTime fromDate,
            DateTime endDate)
        {
            var from = fromDate.Date;
            var to = endDate.Date.AddDays(1);
            var orderItems = _dbContext.Orderitems
                .AsNoTracking()
                .IgnoreQueryFilters()
                .Where(oi =>
                    oi.Product.StoreId == storeId &&
                    oi.Order.Status == enOrderStatus.Delivered && oi.FulfillmentStatus == ItemFulfillmentStatus.Kept &&
                    oi.Order.CreatedAt >= from &&
                    oi.Order.CreatedAt < to);

            var ordersCount = await orderItems.GroupBy(o => o.OrderId).CountAsync();
            var totalSales = await orderItems.SumAsync(o => o.Price * o.Quantity);
            var customerCount = await orderItems.GroupBy(oi => oi.Order.UserId).CountAsync();

            return new ResponseDashboardAnalyticsDto
            {
                OrdersCount = ordersCount,
                TotalSales = totalSales,
                CustomersCount = customerCount
            };
        }

      
        public async Task<List<ResponseGetDiscountProductDto>> SearchAdvancedAsync(string? keyword, enType? type, string? color, enSize? size, decimal? minPrice, decimal? maxPrice, CancellationToken cancellationToken)

        {
            var now = DateTime.UtcNow;
            var colors = (color ?? "")
                .Split(',', StringSplitOptions.RemoveEmptyEntries)
                .ToList();
            var terms = (keyword ?? "")
                .Trim()
                .ToLower()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .ToList();
            IQueryable<Product> query = _dbContext.Products.AsNoTracking();
            foreach (var term in terms)
            {
                var t = term;
                if (TypeAliases.TryGetValue(t, out var aliasType))
                {
                    query = query.Where(p => p.Type == aliasType || p.Name.ToLower().Contains(t));
                    continue;
                }
                query = query.Where(p =>
                    p.Name.ToLower().Contains(t) ||
                    p.Description.ToLower().Contains(t) ||
                    p.ProductVariants.Any(v => !v.IsDeleted && v.Color.ToLower().Contains(t)));
            }

           
            if (type.HasValue)
                query = query.Where(p => p.Type == type.Value);
           
            if (colors.Count > 0)
                query = query.Where(p =>
                    p.ProductVariants.Any(v => !v.IsDeleted && colors.Contains(v.Color)));
            
            if (size.HasValue)
                query = query.Where(p =>
                    p.ProductVariants.Any(v => !v.IsDeleted && v.Size == size.Value));
           
            if (minPrice.HasValue)
            {
                query = query.Where(p =>
                    (
                        p.DiscountPercentage.HasValue &&
                        p.DiscountPercentage.Value > 0 &&
                        p.DiscountStartDate <= now &&
                        p.DiscountEndDate >= now
                            ? p.Price - (p.Price * p.DiscountPercentage.Value / 100m)
                            : p.Price
                    ) >= minPrice.Value);
            }
           
            if (maxPrice.HasValue)
            {
                query = query.Where(p =>
                    (
                        p.DiscountPercentage.HasValue &&
                        p.DiscountPercentage.Value > 0 &&
                        p.DiscountStartDate <= now &&
                        p.DiscountEndDate >= now
                            ? p.Price - (p.Price * p.DiscountPercentage.Value / 100m)
                            : p.Price
                    ) <= maxPrice.Value);
            }
            var rows = await query
                .OrderByDescending(p => p.Id)
                .Select(p => new
                {
                    p.Id,
                    p.Name,
                    p.StoreId,
                    p.Price,
                    p.DiscountPercentage,
                    p.DiscountStartDate,
                    p.DiscountEndDate,
                    PriceAfterDiscount =
                        p.DiscountPercentage.HasValue &&
                        p.DiscountPercentage.Value > 0 &&
                        p.DiscountStartDate <= now &&
                        p.DiscountEndDate >= now
                            ? p.Price - (p.Price * p.DiscountPercentage.Value / 100m)
                            : p.Price,
                    MainImage = p.Image,
                    Variants = p.ProductImages
                        .Where(i => !i.IsDeleted)
                        .OrderByDescending(i => i.IsMain)
                        .ThenBy(i => i.SortOrder)
                        .Select(i => new
                        {
                            i.Color,
                            Image = i.ImageUrl
                        })
                        .ToList()
                })
                .ToListAsync(cancellationToken);
            string PickImage(string? mainImage, IEnumerable<(string? Color, string? Image)> variants)
            {
                var withImage = variants
                    .Where(v => !string.IsNullOrWhiteSpace(v.Image))
                    .ToList();
                if (colors.Count > 0)
                {
                    var byFilter = withImage.FirstOrDefault(v =>
                        v.Color != null && colors.Contains(v.Color));
                    if (byFilter.Image != null) return byFilter.Image;
                }
                if (terms.Count > 0)
                {
                    var byKeyword = withImage.FirstOrDefault(v =>
                        v.Color != null &&
                        terms.Any(t => v.Color.ToLower().Contains(t)));
                    if (byKeyword.Image != null) return byKeyword.Image;
                }
                return mainImage ?? string.Empty;
            }

            return rows
                .Select(r => new ResponseGetDiscountProductDto
                {
                    Id = r.Id,
                    Name = r.Name,
                    StoreId = r.StoreId,
                    Price = r.Price,
                    DiscountPercentage = r.DiscountPercentage,
                    DiscountStartDate = r.DiscountStartDate,
                    DiscountEndDate = r.DiscountEndDate,
                    PriceAfterDiscount = r.PriceAfterDiscount,
                    Image = PickImage(
                        r.MainImage,
                        r.Variants.Select(v => (v.Color, v.Image)))
                })
                .ToList();
        }
        public async Task<List<string>> GetDistinctColorsAsync(CancellationToken cancellationToken)
        {
            return await _dbContext.Set<ProductVariant>()
                .AsNoTracking()
                .Where(v => !v.IsDeleted && v.Color != null && v.Color != "")
                .Select(v => v.Color)
                .Distinct()
                .OrderBy(c => c)
                .ToListAsync(cancellationToken);
        }

        public async Task<Product> GetProductWithStoreAsync(int productId)
        {
            var ret = await _dbContext.Products.Include(p => p.Store).FirstOrDefaultAsync(p => p.Id == productId);
            return ret;
        }
    }
}