using Microsoft.AspNetCore.Identity;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.ClothingItem.Request;
using Zayyen.Application.Dto.ClothingItem.Response;
using Zayyen.Application.Dto.ProductColor.Response;
using Zayyen.Application.Dto.ProductSize.Response;
using Zayyen.Application.Dto.Response;
using Zayyen.Application.Services.Images;
using Zayyen.Core.DtoHelping.ClothingItem;
using Zayyen.Core.DtoHelping.ClothingItem.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Results;

namespace Zayyen.Application.Services.ProductColors
{
    public class ProductColorService : IProductColorService
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductImageRepository _productImageRepository;
        // ← جديد (بدل IProductColorRepository)
        private readonly IProductVariantRepository _productVariantRepository;
        // ← جديد (بدل IProductSizeRepository)
        private readonly IStoreRepository _storeRepository;
        private readonly UserManager<User> _userManager;
        private readonly IImageService _imageService;

        public ProductColorService(
            IProductRepository productRepository,
            IProductImageRepository productImageRepository,
            IProductVariantRepository productVariantRepository,
            IStoreRepository storeRepository,
            UserManager<User> userManager,
            IImageService imageService)
        {
            _productRepository = productRepository;
            _productImageRepository = productImageRepository;
            _productVariantRepository = productVariantRepository;
            _storeRepository = storeRepository;
            _userManager = userManager;
            _imageService = imageService;
        }

        // ------------------------------------------------------------------
        // إضافة لون: صورة جديدة للمنتج بهاللون (أول صورة للون = الرئيسية)
        // ------------------------------------------------------------------
        public async Task<Result<ResponseClothingItemDto>> AddAsync(string userId, int productId, RequestAddClothingItemDto request,CancellationToken cancellationToken)
        {
            var trans = await _productImageRepository.BeginTransactionAsync();
            try
            {
                var product = await _productRepository.GetByIdAsync(productId);
                if (product == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.NotFound("المنتج غير موجود");
                }

                var store = await _storeRepository.GetByIdAsync(product.StoreId);
                if (store == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.NotFound("المتجر غير موجود");
                }

                if (store.OwnerId == null || store.OwnerId != userId)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.BadRequest("المستخدم ليس صاحب المتجر");
                }

                var admin = await _userManager.FindByIdAsync(userId);
                if (admin != null && admin.IsDeleted)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.BadRequest("المستخدم غير موجود");
                }

                if (string.IsNullOrWhiteSpace(request.Color))
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.BadRequest("اللون مطلوب");
                }
                if (string.IsNullOrWhiteSpace(request.ColorHexCode))
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.BadRequest("رمز اللون مطلوب");
                }
                if (!request.ColorHexCode.StartsWith("#"))
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.BadRequest("رمز اللون غير صحيح");
                }

                var color = request.Color.ToLower().Trim();
                // اللون "موجود" إذا في صور أو variants فيه (غير محذوفة)
                if (await _productImageRepository.IsProductHasColorAsync(productId, color))
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.BadRequest("لون موجود مسبقا");
                }

                var image = await _imageService.UploadImageAsync(request.Image);
                if (image == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.BadRequest("لا يمكن رفع الصورة");
                }

                var productImage = new ProductImage
                {
                    ProductId = productId,
                    Color = color,
                    ColorHexCode = request.ColorHexCode,
                    ImageUrl = image.Value,
                    IsMain = true, // أول صورة بهاللون
                    SortOrder = 0
                };

                await _productImageRepository.AddAsync(productImage,cancellationToken);

                var res = new ResponseClothingItemDto
                {
                    Id = productImage.Id,
                    productId = productId,
                    Color = productImage.Color,
                    ColorHexCode = productImage.ColorHexCode,
                    Image = productImage.ImageUrl
                };

                await trans.CommitAsync();
                return Result<ResponseClothingItemDto>.Success(res);
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result<ResponseClothingItemDto>.Failure($"خطا داخلي {ex.Message}");
            }
        }

        // ------------------------------------------------------------------
        // مقاسات لون معيّن (variants المنتج بهاللون)
        // ------------------------------------------------------------------
        public async Task<Result<List<ResponseGetAllSizeDto>>> GetAllSizeByProductColorAsync(int productId, string color)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return Result<List<ResponseGetAllSizeDto>>.NotFound("المنتج غير موجود");

            var colorL = color.ToLower().Trim();
            var variants = await _productVariantRepository.GetAllSizeByProductColor(productId, colorL);
            if (variants.Count == 0)
                return Result<List<ResponseGetAllSizeDto>>.NotFound("اللون غير موجود");

            var sizes = variants.Select(v => new ResponseGetAllSizeDto
            {
                ProductVariantId = v.ProductVariantId, // ← الواجهة بتبعتو للسلة كـ productSizeId
                Size = v.Size,
                IsFoundProduct = v.IsFoundProduct
            }).ToList();

            return Result<List<ResponseGetAllSizeDto>>.Success(sizes);
        }

        // ------------------------------------------------------------------
        // تعديل لون: الاسم لازم يتغير بالصور وبالـ variants كلها
        // ------------------------------------------------------------------
        public async Task<Result<ResponseClothingItemDto>> UpdateAsync(string userId, int productColorId, RequestUpdateClothingItemDto request)
        {
            var trans = await _productImageRepository.BeginTransactionAsync();
            try
            {
                // productColorId = Id الصورة الرئيسية للون
                var mainImage = await _productImageRepository.GetByIdAsync(productColorId);
                if (mainImage == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.NotFound("العنصر غير موجود");
                }

                var product = await _productRepository.GetByIdAsync(mainImage.ProductId);
                if (product == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.NotFound("المنتج غير موجود");
                }

                var store = await _storeRepository.GetByIdAsync(product.StoreId);
                if (store == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.NotFound("المتجر غير موجود");
                }

                if (store.OwnerId == null || store.OwnerId != userId)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.BadRequest("المستخدم ليس صاحب المتجر");
                }

                var admin = await _userManager.FindByIdAsync(userId);
                if (admin != null && admin.IsDeleted)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseClothingItemDto>.BadRequest("المستخدم غير موجود");
                }

                var oldColor = mainImage.Color;
                if (!string.IsNullOrEmpty(request.Color))
                {
                    var newColor = request.Color.ToLower().Trim();
                    if (newColor != oldColor)
                    {
                        if (await _productImageRepository.IsProductHasColorAsync(product.Id, newColor))
                        {
                            await trans.RollbackAsync();
                            return Result<ResponseClothingItemDto>.BadRequest("اللون موجود مسبقا");
                        }

                        // ← جديد: غيّري اسم اللون بكل صور و variants هاللون
                        var colorImages = await _productImageRepository.GetByColorAsync(product.Id, oldColor);
                        foreach (var img in colorImages)
                            img.Color = newColor;

                        var colorVariants = await _productVariantRepository.GetByColorAsync(product.Id, oldColor);
                        foreach (var v in colorVariants)
                            v.Color = newColor;
                    }
                }

                if (request.Image != null)
                {
                    var image = await _imageService.UploadImageAsync(request.Image);
                    if (image == null)
                    {
                        await trans.RollbackAsync();
                        return Result<ResponseClothingItemDto>.BadRequest("لا يمكن رفع الصورة");
                    }
                    mainImage.ImageUrl = image.Value;
                }

                await _productImageRepository.SaveChangesAsync();
                // نفس الـ DbContext: بيحفظ الصور والـ variants
                var res = new ResponseClothingItemDto
                {
                    Id = mainImage.Id,
                    productId = mainImage.ProductId,
                    Color = mainImage.Color,
                    Image = mainImage.ImageUrl,
                    ColorHexCode = mainImage.ColorHexCode
                };

                await trans.CommitAsync();
                return Result<ResponseClothingItemDto>.Success(res);
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result<ResponseClothingItemDto>.Failure($"خطا داخلي {ex.Message}");
            }
        }

        // ------------------------------------------------------------------
        // كل ألوان المنتج (كل لون: صورته الرئيسية + مقاساته)
        // ------------------------------------------------------------------
        public async Task<Result<List<ResponseGetClothingItemDto>>> GetAllClothingItemByProduct(int productId)
        {
            var product = await _productRepository.GetByIdAsync(productId);
            if (product == null)
                return Result<List<ResponseGetClothingItemDto>>.NotFound("المنتج غير موجود");

            var images = await _productImageRepository.GetByProductAsync(productId);
            // غير المحذوفة
            var variants = await _productVariantRepository.GetByProductAsync(productId);
            // غير المحذوفة

            // الألوان = الألوان الموجودة بالصور، مرتبة، والرئيسية أولاً
            var result = images
                .GroupBy(i => i.Color)
                .Select(g =>
                {
                    var main = g.OrderByDescending(i => i.IsMain).ThenBy(i => i.SortOrder).First();
                    return new ResponseGetClothingItemDto
                    {
                        Id = main.Id, // ← "colorId" للواجهة
                        Color = main.Color,
                        ColorHexCode = main.ColorHexCode,
                        Image = main.ImageUrl,
                        ProductSizes = variants
                            .Where(v => v.Color == g.Key)
                            .Select(v => new ResponseGetAllSizeDto
                            {
                                ProductVariantId = v.Id,
                                Size = v.Size,
                                IsFoundProduct = v.IsFoundProduct
                            }).ToList()
                    };
                })
                .ToList();

            return Result<List<ResponseGetClothingItemDto>>.Success(result);
        }

        public async Task<Result<ResponseGetProductColorDto>> GetProductColorById(int productColorId)
        {
            var image = await _productImageRepository.GetByIdAsync(productColorId);
            if (image == null)
                return Result<ResponseGetProductColorDto>.NotFound("العنصر غير موجود");

            var product = await _productRepository.GetByIdAsync(image.ProductId);
            if (product == null)
                return Result<ResponseGetProductColorDto>.NotFound("المنتج غير موجود");

            return Result<ResponseGetProductColorDto>.Success(new ResponseGetProductColorDto
            {
                Id = image.Id,
                Color = image.Color,
                Image = image.ImageUrl
            });
        }

        // ------------------------------------------------------------------
        // الاقتراحات (الاستعلام نفسه بالـ Repository لازم ينعاد كتابته، تحت)
        // ------------------------------------------------------------------
        public async Task<Result<List<ResponseSuggestProductDto>>> GetAllSuggestClothingItemsByProductIdAsync(RequestSuggestProductDto request)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId);
            if (product == null)
                return Result<List<ResponseSuggestProductDto>>.NotFound("المنتج غير موجود");

            var sug = await _productImageRepository.GetAllSuggestClothingItemsByProductId(request.ProductId);
            if (sug == null)
                return Result<List<ResponseSuggestProductDto>>.NotFound("لا يوجد اي اقتراحات للمنتج");

            return Result<List<ResponseSuggestProductDto>>.Success(sug);
        }

        public async Task<Result<List<ResponseSuggestProductDto>>> GetCompleteOutfitAsync(RequestCompleteOutfitDto request)
        {
            var product = await _productRepository.GetByIdAsync(request.ProductId);
            if (product == null)
                return Result<List<ResponseSuggestProductDto>>.NotFound("المنتج غير موجود");

            // request.ColorId = Id الصورة الرئيسية للون (نفس يلي بترجّعه GetAllClothingItemByProduct)
            var outfit = await _productImageRepository.GetAllSuggestClothingItemsByProductId(request.ProductId, request.ColorId);
            return Result<List<ResponseSuggestProductDto>>.Success(outfit ?? new List<ResponseSuggestProductDto>());
        }

        // ------------------------------------------------------------------
        // تنبيهات المخزون (من الـ variants مباشرة)
        // ------------------------------------------------------------------
        public async Task<Result<List<ResponseInventoryAlertDto>>> GetAllProductInventoryAlertAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return Result<List<ResponseInventoryAlertDto>>.NotFound("المستخدم غير موجود");
            if (user.IsBanned)
                return Result<List<ResponseInventoryAlertDto>>.BadRequest("المستخدم محظور");

            var store = await _storeRepository.GetStoreByAdminAsync(userId);
            if (store == null)
                return Result<List<ResponseInventoryAlertDto>>.NotFound("المتجر غير موجود");

            var variants = await _productVariantRepository.GetProductInventoryAlertAsync(store.Id);
            var ret = variants.Select(x => new ResponseInventoryAlertDto
            {
                Id = x.Id,
                ProductId = x.ProductId, // ← كان x.ProductColor.ProductId
                Color = x.Color, // ← كان x.ProductColor.Color
                ColorHexCode = x.ColorHexCode,
                Quantity = x.Quantity,
                Size = x.Size,
            }).ToList();

            return Result<List<ResponseInventoryAlertDto>>.Success(ret);
        }

        // ------------------------------------------------------------------
        // حذف لون: Soft delete لكل صور و variants هاللون
        // ------------------------------------------------------------------
        public async Task<Result> DeleteProductColor(string userId, int productColorId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return Result.NotFound("المستخدم غير موجود");
            if (user.IsBanned)
                return Result.BadRequest("المستخدم محظور");

            var store = await _storeRepository.GetStoreByAdminAsync(userId);
            if (store == null)
                return Result.NotFound("المتجر غير موجود");

            var image = await _productImageRepository.GetWithProductAsync(productColorId);
            // مع Include(Product)
            if (image == null)
                return Result.NotFound("اللون غير موجود");
            if (image.Product.StoreId != store.Id)
                return Result.BadRequest("المستخدم ليس صاحب المتجر");

            var colorImages = await _productImageRepository.GetByColorAsync(image.ProductId, image.Color);
            foreach (var img in colorImages)
                img.IsDeleted = true;

            var colorVariants = await _productVariantRepository.GetByColorAsync(image.ProductId, image.Color);
            foreach (var v in colorVariants)
                v.IsDeleted = true;

            await _productImageRepository.SaveChangesAsync();
            return Result.Success("تم الحذف بنجاح");
        }
    }
}