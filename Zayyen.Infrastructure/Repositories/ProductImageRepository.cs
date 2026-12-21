using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Abstacts;
using Zayyen.Core;
using Zayyen.Core.DtoHelping.ClothingItem.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Helping;
using Zayyen.Database;

namespace Zayyen.Infrastructure.Repositories
{
    public class ProductImageRepository : GenericRepositoryAsync<ProductImage>, IProductImageRepository
    {
        public ProductImageRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<ResponseSuggestProductDto>> GetAllSuggestClothingItemsByProductId(int productId, int? colorId = null, int perSlot = 4)
        {
            var prod = await _dbContext.Products.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == productId && !p.IsDeleted);
            if (prod == null) return new List<ResponseSuggestProductDto>();

            var allowedTypes = OutfitRules.AllowedTypes(prod.Type);
            if (allowedTypes.Count == 0) return new List<ResponseSuggestProductDto>();

            // لون القطعة الأساسية (للمطابقة)
            string? baseHex = colorId.HasValue
                ? await _dbContext.ProductImages.AsNoTracking()
                    .Where(i => i.Id == colorId.Value && i.ProductId == productId && !i.IsDeleted)
                    .Select(i => i.ColorHexCode)
                    .FirstOrDefaultAsync()
                : null;

            // احتياط: إذا الواجهة ما بعتت اللون، أول لون للمنتج
            if (baseHex == null)
            {
                baseHex = await _dbContext.ProductImages.AsNoTracking()
                    .Where(i => i.ProductId == productId && !i.IsDeleted)
                    .OrderByDescending(i => i.IsMain).ThenBy(i => i.Id)
                    .Select(i => i.ColorHexCode)
                    .FirstOrDefaultAsync();
            }

            // المرشحين: الصورة الرئيسية لكل لون، بشرط وجود مقاس متوفر بنفس المنتج واللون
            var raw = await _dbContext.ProductImages.AsNoTracking()
                .Where(i => i.IsMain && !i.IsDeleted
                    && i.ProductId != productId
                    && !i.Product.IsDeleted
                    && i.Product.Gender == prod.Gender
                    && allowedTypes.Contains(i.Product.Type)
                    && _dbContext.ProductVariants.Any(v => v.ProductId == i.ProductId
                        && v.Color == i.Color
                        && !v.IsDeleted
                        && v.Quantity > 0))
                .Select(i => new
                {
                    ColorId = i.Id,
                    // أول مقاس متوفر لهاللون (ProductVariant)، هو يلي بيرجع كـ ProductVariantId
                    VariantId = _dbContext.ProductVariants
                        .Where(v => v.ProductId == i.ProductId
                            && v.Color == i.Color
                            && !v.IsDeleted
                            && v.Quantity > 0)
                        .OrderBy(v => v.Id)
                        .Select(v => v.Id)
                        .FirstOrDefault(),
                    i.ProductId,
                    i.Color,
                    i.ColorHexCode,
                    ColorImage = i.ImageUrl,
                    i.Product.StoreId,
                    StoreName = i.Product.Store.StoreName,
                    i.Product.Name,
                    i.Product.Type,
                    i.Product.Season,
                    i.Product.Occasion,
                    i.Product.Gender,
                    i.Product.Price,
                    i.Product.DiscountPercentage,
                    i.Product.DiscountStartDate,
                    i.Product.DiscountEndDate,
                    Rating = i.Product.Ratings.Any(r => r.RatingValue.HasValue)
                        ? i.Product.Ratings.Where(r => r.RatingValue.HasValue).Average(r => r.RatingValue!.Value)
                        : 0
                })
                .ToListAsync();

            // الخانة بتنحسب بالذاكرة (ما بتنترجم لـ SQL)
            var candidates = raw.Select(c => new
            {
                c.ColorId,
                c.VariantId,
                c.ProductId,
                c.Color,
                c.ColorHexCode,
                c.ColorImage,
                c.StoreId,
                c.StoreName,
                c.Name,
                c.Type,
                c.Season,
                c.Occasion,
                c.Gender,
                c.Price,
                c.DiscountPercentage,
                c.DiscountStartDate,
                c.DiscountEndDate,
                Rating = (double)c.Rating,
                Slot = OutfitRules.SlotOf(c.Type)?.ToString() ?? ""
            }).ToList();

            var now = DateTime.UtcNow;

            // 1) فلترة المناسبة والفصل
            var filtered = candidates
                .Where(c => OutfitRules.OccasionOk(prod.Occasion, c.Occasion)
                    && OutfitRules.SeasonOk(prod.Season, c.Season))
                .ToList();

            // 2) مرحلة أولى: أفضل لون لكل منتج مقابل القطعة الأساسية
            var pass1 = filtered
                .Select(c => new
                {
                    Item = c,
                    Score = ColorMatcher.ScoreFine(baseHex, c.ColorHexCode)
                })
                .GroupBy(x => x.Item.ProductId)
                .Select(g => g.OrderByDescending(x => x.Score).ThenBy(x => x.Item.ColorId).First())
                .ToList();

            // 3) "مرساة" لكل خانة
            var anchors = pass1
                .GroupBy(x => x.Item.Slot)
                .Select(g => g.OrderByDescending(x => x.Score)
                    .ThenByDescending(x => x.Item.Rating)
                    .First().Item)
                .ToList();

            // 4) مرحلة ثانية: الأولوية للقطعة الأساسية، والمراسي بتكسر التعادل
            const double TieZone = 0.3;
            var scored = filtered
                .Select(c =>
                {
                    var others = anchors.Where(a => a.Slot != c.Slot)
                        .Select(a => a.ColorHexCode).ToList();
                    var all = new List<string?> { baseHex };
                    all.AddRange(others);
                    return new
                    {
                        Item = c,
                        BaseScore = ColorMatcher.ScoreFine(baseHex, c.ColorHexCode),
                        OutfitScore = ColorMatcher.ScoreOutfit(c.ColorHexCode, others),
                        TotalScore = ColorMatcher.ScoreOutfit(c.ColorHexCode, all)
                    };
                })
                .ToList();

            // أفضل لون لكل منتج
            var bestPerProduct = scored
                .GroupBy(x => x.Item.ProductId)
                .Select(g =>
                {
                    var bestBase = g.Max(x => x.BaseScore);
                    return g.Where(x => x.BaseScore >= bestBase - TieZone)
                        .OrderByDescending(x => x.OutfitScore)
                        .ThenByDescending(x => x.BaseScore)
                        .ThenBy(x => x.Item.ColorId)
                        .First();
                })
                .ToList();

            // أفضل perSlot من كل خانة
            var top = bestPerProduct
                .GroupBy(x => x.Item.Slot)
                .SelectMany(g => g
                    .OrderByDescending(x => x.TotalScore)
                    .ThenByDescending(x => x.Item.Season == prod.Season)
                    .ThenByDescending(x => x.Item.Rating)
                    .Take(perSlot))
                .ToList();

            var result = top.Select(x =>
            {
                var c = x.Item;
                var discountActive = (c.DiscountPercentage ?? 0) > 0
                    && (c.DiscountStartDate == null || c.DiscountStartDate <= now)
                    && (c.DiscountEndDate == null || c.DiscountEndDate >= now);

                return new ResponseSuggestProductDto
                {
                    ProductId = c.ProductId,
                    ProductVariantId = c.VariantId,
                    StoreId = c.StoreId,
                    StoreName = c.StoreName,
                    ImageUrl = c.ColorImage,
                    Name = c.Name,
                    Color = c.Color,
                    ColorHexCode = c.ColorHexCode,
                    Gender = c.Gender,
                    Type = c.Type,
                    Season = c.Season,
                    Occasion = c.Occasion,
                    Price = c.Price,
                    PriceAfterDiscount = discountActive
                        ? c.Price - c.Price * (c.DiscountPercentage ?? 0) / 100m
                        : c.Price,
                    RatingValue = c.Rating,
                    Slot = c.Slot
                };
            }).ToList();

            return result;
        }

        public async Task<List<ProductImage>> GetByColorAsync(int productId, string color)
        {
            var res = await _dbContext.ProductImages
                .Where(i => i.ProductId == productId && i.Color == color)
                .OrderBy(i => i.SortOrder)
                .ToListAsync();
            return res;
        }

        public async Task<List<ProductImage>> GetByProductAsync(int productId)
        {
            var res = await _dbContext.ProductImages.AsNoTracking()
                .Where(i => i.ProductId == productId)
                .OrderBy(i => i.SortOrder)
                .ToListAsync();
            return res;
        }

        public async Task<ProductImage?> GetWithProductAsync(int id)
        {
            var res = await _dbContext.ProductImages.Include(i => i.Product)
                .FirstOrDefaultAsync(i => i.Id == id);
            return res;
        }

        public async Task<bool> IsProductHasColorAsync(int productId, string color)
        {
            var res = await _dbContext.ProductImages.AnyAsync(i => i.ProductId == productId && i.Color == color)
                || await _dbContext.ProductVariants.AnyAsync(v => v.ProductId == productId && v.Color == color);
            return res;
        }
    }
}