using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Zayyen.Application.Abstacts;
using Zayyen.Core;
using Zayyen.Core.DtoHelping.ClothingItem.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Enums;
using Zayyen.Core.Helping;
using Zayyen.Database;

namespace Zayyen.Infrastructure.Repositories
{
    public class ProductVariantRepository : GenericRepositoryAsync<ProductVariant>, IProductVariantRepository
    {
        public ProductVariantRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public Dictionary<MatchRule, List<MatchRule>> OutfitMatching =
            new Dictionary<MatchRule, List<MatchRule>>
            {
                {
                    new MatchRule(enType.Shirt, enOccasion.Casual),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Pants, enOccasion.Casual),
                        new MatchRule(enType.Shoes, enOccasion.Sport),
                        new MatchRule(enType.ShortPants, enOccasion.Casual)
                    }
                },
                {
                    new MatchRule(enType.T_shirt, enOccasion.Casual),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Pants, enOccasion.Casual),
                        new MatchRule(enType.Shoes, enOccasion.Sport),
                        new MatchRule(enType.ShortPants, enOccasion.Casual)
                    }
                },
                {
                    new MatchRule(enType.Pants, enOccasion.Casual),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Shirt, enOccasion.Casual),
                        new MatchRule(enType.Shoes, enOccasion.Sport),
                        new MatchRule(enType.T_shirt, enOccasion.Casual)
                    }
                },
                {
                    new MatchRule(enType.Shirt, enOccasion.Sport),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Pants, enOccasion.Casual),
                        new MatchRule(enType.Shoes, enOccasion.Sport),
                    }
                },
                {
                    new MatchRule(enType.T_shirt, enOccasion.Sport),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Pants, enOccasion.Casual),
                        new MatchRule(enType.Shoes, enOccasion.Sport),
                    }
                },
                {
                    new MatchRule(enType.ShortPants, enOccasion.Casual),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Shirt, enOccasion.Casual),
                        new MatchRule(enType.Shoes, enOccasion.Sport),
                        new MatchRule(enType.T_shirt, enOccasion.Casual)
                    }
                },
                {
                    new MatchRule(enType.Dress, enOccasion.Party),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Shoes, enOccasion.Formal),
                        new MatchRule(enType.Shoes, enOccasion.Party),
                    }
                },
                {
                    new MatchRule(enType.Skirt, enOccasion.Party),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Shirt, enOccasion.Party),
                        new MatchRule(enType.Shoes, enOccasion.Formal),
                        new MatchRule(enType.Shoes, enOccasion.Party),
                    }
                },
                {
                    new MatchRule(enType.Shoes, enOccasion.Party),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Shirt, enOccasion.Party),
                        new MatchRule(enType.Skirt, enOccasion.Party),
                        new MatchRule(enType.Dress, enOccasion.Party),
                    }
                },
                {
                    new MatchRule(enType.Shoes, enOccasion.Sport),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Shirt, enOccasion.Casual),
                        new MatchRule(enType.T_shirt, enOccasion.Casual),
                        new MatchRule(enType.Pants, enOccasion.Casual),
                        new MatchRule(enType.ShortPants, enOccasion.Casual),
                        new MatchRule(enType.SportSet, enOccasion.Sport),
                    }
                },
                {
                    new MatchRule(enType.SportSet, enOccasion.Sport),
                    new List<MatchRule>
                    {
                        new MatchRule(enType.Shoes, enOccasion.Sport)
                    }
                }
            };

        // ------------------------------------------------------------------
        // جلب Variant
        // ------------------------------------------------------------------
        public async Task<ProductVariant?> GetProductSizeAsync(int productVariantId)
        {
            var res = await _dbContext.ProductVariants.FirstOrDefaultAsync(e => e.Id == productVariantId);
            return res;
        }

        // colorHex: بيقبل كود اللون (#RRGGBB) أو اسم اللون
        public async Task<ProductVariant?> GetProductSizeByProductColorAndSizeAsync(int productId, string colorHex, enSize? size)
        {
            var res = await _dbContext.ProductVariants.FirstOrDefaultAsync(e =>
                e.ProductId == productId
                && (e.ColorHexCode == colorHex || e.Color == colorHex)
                && e.Size == size);
            return res;
        }

        // ------------------------------------------------------------------
        // اقتراح الإطلالة
        // ------------------------------------------------------------------
        public async Task<List<ResponseSuggestProductDto>> GetAllSuggestClothingItemsByProductId(
            int productId, string? colorHex, int perSlot = 4)
        {
            var prod = await _dbContext.Products.AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == productId && !e.IsDeleted);
            if (prod == null) return new List<ResponseSuggestProductDto>();

            var allowedTypes = OutfitRules.AllowedTypes(prod.Type);
            if (allowedTypes.Count == 0) return new List<ResponseSuggestProductDto>();

            // لون المنتج الحالي (للمطابقة)
            string? baseHex = null;
            if (!string.IsNullOrWhiteSpace(colorHex))
            {
                baseHex = await _dbContext.ProductVariants.AsNoTracking()
                    .Where(v => v.ProductId == productId && !v.IsDeleted && (v.ColorHexCode == colorHex || v.Color == colorHex))
                    .Select(v => v.ColorHexCode)
                    .FirstOrDefaultAsync();
            }

            // احتياط: إذا الواجهة ما بعتت اللون، منستخدم أول لون للمنتج
            if (baseHex == null)
            {
                baseHex = await _dbContext.ProductVariants.AsNoTracking()
                    .Where(v => v.ProductId == productId && !v.IsDeleted)
                    .OrderBy(v => v.Id)
                    .Select(v => v.ColorHexCode)
                    .FirstOrDefaultAsync();
            }

            // 1) الألوان المرشحة: كل (منتج + لون) فيه مقاس متوفر على الأقل
            // ColorId = أقل Id لـ Variant متوفر بهاللون (بيمثّل اللون بالواجهة)
            var candidateColors = await _dbContext.ProductVariants.AsNoTracking()
                .Where(v => v.ProductId != productId
                    && !v.IsDeleted
                    && !v.Product.IsDeleted
                    && v.Quantity > 0
                    && v.Product.Gender == prod.Gender
                    && allowedTypes.Contains(v.Product.Type))
                .GroupBy(v => new
                {
                    v.ProductId,
                    v.Color,
                    v.ColorHexCode
                })
                .Select(g => new
                {
                    g.Key.ProductId,
                    g.Key.Color,
                    g.Key.ColorHexCode,
                    ColorId = g.Min(x => x.Id)
                })
                .ToListAsync();

            if (candidateColors.Count == 0) return new List<ResponseSuggestProductDto>();

            var productIds = candidateColors.Select(c => c.ProductId).Distinct().ToList();

            // 2) بيانات المنتجات
            var products = await _dbContext.Products.AsNoTracking()
                .Where(p => productIds.Contains(p.Id))
                .Select(p => new
                {
                    p.Id,
                    p.StoreId,
                    StoreName = p.Store.StoreName,
                    p.Name,
                    p.Type,
                    p.Season,
                    p.Occasion,
                    p.Gender,
                    p.Price,
                    p.DiscountPercentage,
                    p.DiscountStartDate,
                    p.DiscountEndDate,
                    Rating = p.Ratings.Any(r => r.RatingValue.HasValue)
                        ? p.Ratings.Where(r => r.RatingValue.HasValue).Average(r => r.RatingValue!.Value)
                        : 0
                })
                .ToListAsync();

            var productsById = products.ToDictionary(p => p.Id);

            // 3) الصور: الأساسية أول، ثم حسب SortOrder
            var images = await _dbContext.ProductImages.AsNoTracking()
                .Where(i => productIds.Contains(i.ProductId) && !i.IsDeleted)
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.SortOrder)
                .ToListAsync();

            // صورة اللون المطلوب (بالاسم أولاً ثم بالكود)، وإلا أي صورة للمنتج
            // الصور مرتبة: الرئيسية أولاً، فبتطلع الرئيسية للون
            string? ImageFor(int pid, string color, string hex) =>
                images.Where(i => i.ProductId == pid
                    && string.Equals(i.Color?.Trim(), color?.Trim(), StringComparison.OrdinalIgnoreCase))
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()
                ?? images.Where(i => i.ProductId == pid
                    && string.Equals(i.ColorHexCode, hex, StringComparison.OrdinalIgnoreCase))
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault()
                ?? images.Where(i => i.ProductId == pid)
                    .Select(i => i.ImageUrl)
                    .FirstOrDefault();

            // 4) دمج الألوان مع بيانات المنتج (بنفس الشكل القديم، فباقي الخوارزمية ما بتتغير)
            var candidates = candidateColors
                .Where(c => productsById.ContainsKey(c.ProductId))
                .Select(c =>
                {
                    var p = productsById[c.ProductId];
                    return new
                    {
                        ColorId = c.ColorId,
                        c.ProductId,
                        c.Color,
                        c.ColorHexCode,
                        ColorImage = ImageFor(c.ProductId, c.Color, c.ColorHexCode),
                        p.StoreId,
                        p.StoreName,
                        p.Name,
                        p.Type,
                        p.Season,
                        p.Occasion,
                        p.Gender,
                        p.Price,
                        p.DiscountPercentage,
                        p.DiscountStartDate,
                        p.DiscountEndDate,
                        p.Rating,
                        Slot = OutfitRules.SlotOf(p.Type).ToString()
                    };
                })
                .ToList();

            var now = DateTime.UtcNow;

            // 1) فلترة المناسبة والفصل
            var filtered = candidates
                .Where(c => OutfitRules.OccasionOk(prod.Occasion, c.Occasion)
                    && OutfitRules.SeasonOk(prod.Season, c.Season))
                .ToList();

            if (filtered.Count == 0) return new List<ResponseSuggestProductDto>();

            // 2) تقييم كل لون (لكل منتج) مقابل القطعة الأساسية
            var baseScores = filtered
                .Select(c => ColorMatcher.ScoreFine(baseHex, c.ColorHexCode))
                .ToList();

            // 3) مجموعة مرشحين لكل خانة: أفضل الألوان المتوافقة مع القطعة الأساسية
            const int PoolSize = 8;
            var pools = Enumerable.Range(0, filtered.Count)
                .Where(i => baseScores[i] >= 2)
                .GroupBy(i => filtered[i].Slot)
                .Select(g => g.OrderByDescending(i => baseScores[i])
                    .ThenByDescending(i => filtered[i].Rating)
                    .Take(PoolSize)
                    .ToList())
                .ToList();

            // 4) نبحث عن أفضل تركيبة: قطعة من كل خانة، بحيث تتناسق مع القطعة الأساسية ومع بعضها
            double ScoreCombo(int[] combo)
            {
                if (combo.Length == 0) return 0;
                var hexes = combo.Select(i => filtered[i].ColorHexCode).ToList();
                double total = 0;
                int count = 0, clashes = 0;
                foreach (var hex in hexes)
                {
                    var s = ColorMatcher.ScoreFine(baseHex, hex);
                    total += s;
                    count++;
                    if (s < 1) clashes++;
                }
                for (int a = 0; a < hexes.Count; a++)
                    for (int b = a + 1; b < hexes.Count; b++)
                    {
                        var s = ColorMatcher.ScoreFine(hexes[a], hexes[b]);
                        total += s;
                        count++;
                        if (s < 1) clashes++;
                    }
                var rating = combo.Average(i => (double)filtered[i].Rating);
                // أي تعارض بيخسّر التركيبة كتير، والتقييم بس لكسر التعادل
                return total / count - clashes * 2 + rating * 0.01;
            }

            var current = new int[pools.Count];
            var bestCombo = new int[0];
            var bestComboScore = double.MinValue;

            void Search(int depth)
            {
                if (depth == pools.Count)
                {
                    var score = ScoreCombo(current);
                    if (score > bestComboScore)
                    {
                        bestComboScore = score;
                        bestCombo = (int[])current.Clone();
                    }
                    return;
                }
                foreach (var idx in pools[depth])
                {
                    current[depth] = idx;
                    Search(depth + 1);
                }
            }

            Search(0);

            // "المراسي": القطع المتناسقة مع بعضها واللي بنقيّس عليها باقي الألوان
            var anchors = bestCombo.Select(i => filtered[i]).ToList();

            // 5) كل لون بيتقيّم مقابل (القطعة الأساسية + مراسي الخانات التانية)
            const double TieZone = 0.3;
            var scored = filtered
                .Select((c, i) =>
                {
                    var others = anchors
                        .Where(a => a.Slot != c.Slot)
                        .Select(a => a.ColorHexCode)
                        .ToList();
                    var all = new List<string?> { baseHex };
                    all.AddRange(others);
                    return new
                    {
                        Item = c,
                        BaseScore = baseScores[i],
                        OutfitScore = ColorMatcher.ScoreOutfit(c.ColorHexCode, others),
                        TotalScore = ColorMatcher.ScoreOutfit(c.ColorHexCode, all)
                    };
                })
                .ToList();

            var result = scored
                // لكل منتج: الألوان القريبة بالتوافق مع القطعة الأساسية، وبينها منختار الأنسب للإطلالة
                .GroupBy(x => x.Item.ProductId)
                .Select(g =>
                {
                    var bestBase = g.Max(x => x.BaseScore);
                    return g.Where(x => x.BaseScore >= bestBase - TieZone)
                        .OrderByDescending(x => x.TotalScore)
                        .ThenByDescending(x => x.BaseScore)
                        .ThenBy(x => x.Item.ColorId)
                        .First();
                })
                // من كل خانة: أفضل perSlot
                .GroupBy(x => x.Item.Slot)
                .SelectMany(g => g.OrderByDescending(x => x.TotalScore)
                    .ThenByDescending(x => x.Item.Season == prod.Season)
                    .ThenByDescending(x => x.Item.Rating)
                    .Take(perSlot))
                .Select(x =>
                {
                    var c = x.Item;
                    var discountActive = (c.DiscountPercentage ?? 0) > 0
                        && (c.DiscountStartDate == null || c.DiscountStartDate <= now)
                        && (c.DiscountEndDate == null || c.DiscountEndDate >= now);
                    return new ResponseSuggestProductDto
                    {
                        ProductId = c.ProductId,
                        ProductVariantId = c.ColorId, // Id أول مقاس (Variant) متوفر بهاللون
                        StoreId = c.StoreId,
                        StoreName = c.StoreName,
                        ImageUrl = c.ColorImage, // صورة اللون المقترح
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
                })
                .ToList();

            return result;
        }

        // ------------------------------------------------------------------
        // الألوان والمقاسات
        // ------------------------------------------------------------------
        // ألوان المنتج. Id = Id الصورة الرئيسية للون (من ProductImages)، والواجهة بتبعته كـ colorId للإطلالة
        // ⚠️ لازم ResponseGetAllColorDto فيه الخاصيتين: int Id و string Image (ضيفيهم إذا ناقصين)
        public async Task<List<ResponseGetAllColorDto>> GetAllColorByProduct(int productId)
        {
            var colors = await _dbContext.ProductVariants.AsNoTracking()
                .Where(v => v.ProductId == productId && !v.IsDeleted)
                .GroupBy(v => new
                {
                    v.Color,
                    v.ColorHexCode
                })
                .Select(g => new
                {
                    g.Key.Color,
                    g.Key.ColorHexCode,
                    IsFoundProduct = g.Any(x => x.Quantity > 0)
                })
                .ToListAsync();

            // صور المنتج: الرئيسية أولاً
            var images = await _dbContext.ProductImages.AsNoTracking()
                .Where(i => i.ProductId == productId && !i.IsDeleted)
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.SortOrder)
                .ToListAsync();

            return colors
                .OrderBy(c => c.Color)
                .Select(c =>
                {
                    var img = images.FirstOrDefault(i =>
                        string.Equals(i.Color?.Trim(), c.Color?.Trim(), StringComparison.OrdinalIgnoreCase))
                        ?? images.FirstOrDefault(i =>
                        string.Equals(i.ColorHexCode, c.ColorHexCode, StringComparison.OrdinalIgnoreCase));
                    return new ResponseGetAllColorDto
                    {
                        Id = img?.Id ?? 0,
                        Color = c.Color,
                        ColorHexCode = c.ColorHexCode,
                        Image = img?.ImageUrl ?? string.Empty,
                        IsFoundProduct = c.IsFoundProduct
                    };
                })
                .ToList();
        }

        // كل مقاسات المنتج (صف لكل لون + مقاس). ProductSizeId = Id الـ Variant
        public async Task<List<ResponseGetAllSizeDto>> GetAllSizeByProduct(int productId)
        {
            var res = await _dbContext.ProductVariants.AsNoTracking()
                .Where(v => v.ProductId == productId && !v.IsDeleted && v.Size != null)
                .Select(v => new ResponseGetAllSizeDto
                {
                    ProductVariantId = v.Id,
                    Size = v.Size!.Value,
                    IsFoundProduct = v.Quantity > 0
                })
                .OrderBy(e => e.Size)
                .ToListAsync();
            return res;
        }

        public async Task<bool> IsProductColorHasSizeAsync(int productId, enSize Size, string Color)
        {
            var res = await _dbContext.ProductVariants.AnyAsync(e =>
                e.ProductId == productId
                && !e.IsDeleted
                && e.Size == Size
                && (e.Color == Color || e.ColorHexCode == Color));
            return res;
        }

        // كل Variants المنتج (بدل ProductColor مع المقاسات). التجميع حسب اللون بيصير عند المستدعي
        public async Task<List<ProductVariant>> GetAllClothingItemByProductAsync(int productId)
        {
            var res = await _dbContext.ProductVariants
                .Where(e => e.ProductId == productId && !e.IsDeleted)
                .OrderBy(e => e.Color)
                .ThenBy(e => e.Size)
                .ToListAsync();
            return res;
        }

        // مقاسات لون معيّن. colorHex بيقبل كود اللون أو اسمه (عشان الواجهة القديمة اللي بتبعت اسم اللون)
        public async Task<List<ResponseGetAllSizeDto>> GetAllSizeByProductColor(int productId, string colorHex)
        {
            var res = await _dbContext.ProductVariants.AsNoTracking()
                .Where(v => v.ProductId == productId
                    && !v.IsDeleted
                    && (v.ColorHexCode == colorHex || v.Color == colorHex)
                    && v.Size != null)
                .Select(v => new ResponseGetAllSizeDto
                {
                    ProductVariantId = v.Id,
                    Size = v.Size!.Value,
                    IsFoundProduct = v.Quantity > 0
                })
                .OrderBy(e => e.Size)
                .ToListAsync();
            return res;
        }

        // بيرجّع رقم المنتج من رقم الـ Variant (0 إذا ما انلاقى)
        public async Task<int> GetProductByProductColorAsync(int productVariantId)
        {
            var productId = await _dbContext.ProductVariants.AsNoTracking()
                .Where(e => e.Id == productVariantId)
                .Select(e => e.ProductId)
                .FirstOrDefaultAsync();
            return productId;
        }

        // ------------------------------------------------------------------
        // تنبيهات المخزون (الـ Variants الكميتها 5 أو أقل، الأقل كمية أول)
        // ------------------------------------------------------------------
        public async Task<List<ProductVariant>> GetProductInventoryAlertAsync(int storeId)
        {
            var res = await _dbContext.ProductVariants.AsNoTracking()
                .Include(e => e.Product)
                .Where(e => e.Product.StoreId == storeId && !e.IsDeleted && !e.Product.IsDeleted && e.Quantity <= 5)
                .OrderBy(e => e.Quantity)
                .ToListAsync();
            return res;
        }

        // ------------------------------------------------------------------
        // الصور (من ProductImage)
        // ------------------------------------------------------------------
        // صورة اللون (الأساسية أول)، وإلا أي صورة للمنتج. color بيقبل اسم اللون أو كوده
        public async Task<string?> GetClothingItemImageAsync(int productId, string color)
        {
            var image = await _dbContext.ProductImages.AsNoTracking()
                .Where(i => i.ProductId == productId && !i.IsDeleted && (i.Color == color || i.ColorHexCode == color))
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .FirstOrDefaultAsync();
            if (image != null) return image;

            return await _dbContext.ProductImages.AsNoTracking()
                .Where(i => i.ProductId == productId && !i.IsDeleted)
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.SortOrder)
                .Select(i => i.ImageUrl)
                .FirstOrDefaultAsync();
        }

        // جديد: كل صور المنتج (لصفحة التفاصيل والتعديل)
        public async Task<List<ProductImage>> GetImagesByProductAsync(int productId)
        {
            var res = await _dbContext.ProductImages.AsNoTracking()
                .Where(i => i.ProductId == productId && !i.IsDeleted)
                .OrderByDescending(i => i.IsMain)
                .ThenBy(i => i.SortOrder)
                .ToListAsync();
            return res;
        }

        // ------------------------------------------------------------------
        // مساعدات
        // ------------------------------------------------------------------
        // أول Variant بهاللون (بدل ProductColor)
        public async Task<ProductVariant?> GetProductColorIdAsync(int productId, string color)
        {
            var res = await _dbContext.ProductVariants
                .Where(p => p.ProductId == productId && !p.IsDeleted && (p.Color == color || p.ColorHexCode == color))
                .OrderBy(p => p.Id)
                .FirstOrDefaultAsync();
            return res;
        }

        public async Task<bool> IsProductHasColorAsync(int productId, string color)
        {
            var res = await _dbContext.ProductVariants.AnyAsync(e =>
                e.ProductId == productId && !e.IsDeleted && (e.Color == color || e.ColorHexCode == color));
            return res;
        }

        // Variant مع المنتج (بدل ProductColor مع المنتج)
        public async Task<ProductVariant?> GetProductColorWithProductAsync(int productVariantId)
        {
            var res = await _dbContext.ProductVariants
                .Include(e => e.Product)
                .FirstOrDefaultAsync(e => e.Id == productVariantId);
            return res;
        }

        public async Task<List<ProductVariant>> GetByColorAsync(int productId, string color)
        {
            return await _dbContext.ProductVariants
                .Where(v => v.ProductId == productId && v.Color == color && !v.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<ProductVariant>> GetByProductAsync(int productId)
        {
            return await _dbContext.ProductVariants.AsNoTracking()
                .Where(v => v.ProductId == productId && !v.IsDeleted)
                .ToListAsync();
        }

        public async Task<bool> ExistsAsync(int productId, string color, enSize? size)
        {
            return await _dbContext.ProductVariants.AnyAsync(v =>
                v.ProductId == productId && v.Color == color && v.Size == size);
        }
    }
}