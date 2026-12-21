using Zayyen.Application.Dto.ProductSize.Request;
using Zayyen.Application.Dto.ProductSize.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Services.ProductSizes
{
    public class ProductSizeService : IProductSizeService
    {
        private readonly IProductImageRepository _productImageRepository;
        // ← بدل IProductColorRepository
        private readonly IProductVariantRepository _productVariantRepository;
        // ← بدل IProductSizeRepository
        private readonly IStoreRepository _storeRepository;
        private readonly IProductRepository _productRepository;
        private readonly UserManager<User> _userManager;

        public ProductSizeService(
            IProductImageRepository productImageRepository,
            IProductVariantRepository productVariantRepository,
            IStoreRepository storeRepository,
            IProductRepository productRepository,
            UserManager<User> userManager)
        {
            _productImageRepository = productImageRepository;
            _productVariantRepository = productVariantRepository;
            _storeRepository = storeRepository;
            _productRepository = productRepository;
            _userManager = userManager;
        }

        private static bool IsShoeSize(enSize size) =>
            size == enSize.Shoe36 || size == enSize.Shoe37 || size == enSize.Shoe38 ||
            size == enSize.Shoe39 || size == enSize.Shoe40 || size == enSize.Shoe41 ||
            size == enSize.Shoe42 || size == enSize.Shoe43 || size == enSize.Shoe44 ||
            size == enSize.Shoe45;

        // فحص مشترك: المستخدم فعّال وصاحب متجر المنتج
        private async Task<Result> CheckOwnerAsync(string userId, Product product)
        {
            var store = await _storeRepository.GetByIdAsync(product.StoreId);
            if (store == null) return Result.NotFound("المتجر غير موجود");
            var admin = await _userManager.FindByIdAsync(userId);
            if (admin == null || admin.IsDeleted) return Result.BadRequest("المستخدم غير موجود");
            if (store.OwnerId == null || store.OwnerId != userId)
                return Result.BadRequest("المستخدم ليس صاحب المتجر");
            return Result.Success("ok");
        }

        // ------------------------------------------------------------------
        // إضافة مقاسات للون. productColorId = Id الصورة الرئيسية للون
        // ------------------------------------------------------------------
        public async Task<Result<List<ResponseGetProductSizeDto>>> AddAsync(string userId, int ProductColorId, List<RequestProductSizeDto> request, CancellationToken cancellationToken = default)
        {
            var colorImage = await _productImageRepository.GetByIdAsync(ProductColorId);
            if (colorImage == null)
                return Result<List<ResponseGetProductSizeDto>>.NotFound("اللون غير موجود");

            var product = await _productRepository.GetByIdAsync(colorImage.ProductId);
            if (product == null)
                return Result<List<ResponseGetProductSizeDto>>.NotFound("المنتج غير موجود");

            var check = await CheckOwnerAsync(userId, product);
            if (!check.IsSuccess)
                return Result<List<ResponseGetProductSizeDto>>.BadRequest("المستخدم ليس صاحب المتجر");

            if (request == null || request.Count == 0)
                return Result<List<ResponseGetProductSizeDto>>.BadRequest("يجب ادخال القياسات");

            if (request.Any(e => e.Quantity <= 0))
                return Result<List<ResponseGetProductSizeDto>>.BadRequest("الكمية يجب ان تكون اكبر من 0");

            var sizes = request.Select(e => e.Size).Distinct().ToList();
            if (sizes.Count != request.Count)
                return Result<List<ResponseGetProductSizeDto>>.BadRequest("يوجد قياسات مكررة");

            foreach (var size in sizes)
            {
                if (product.Type != enType.Shoes && IsShoeSize(size))
                    return Result<List<ResponseGetProductSizeDto>>.BadRequest("لا يمكن اضافة هذا المقاس للملابس");
                if (product.Type == enType.Shoes && !IsShoeSize(size))
                    return Result<List<ResponseGetProductSizeDto>>.BadRequest("لا يمكن اضافة هذا المقاس للاحذية");
            }

            foreach (var item in request)
            {
                if (await _productVariantRepository.ExistsAsync(product.Id, colorImage.Color, item.Size))
                    return Result<List<ResponseGetProductSizeDto>>.BadRequest("المنتج متوفر مسبقا");
            }

            var variants = request.Select(e => new ProductVariant
            {
                ProductId = product.Id,
                Color = colorImage.Color, // من صورة اللون
                ColorHexCode = colorImage.ColorHexCode, // من صورة اللون
                Size = e.Size,
                Quantity = e.Quantity
            }).ToList();

            await _productVariantRepository.AddRangeAsync(variants, cancellationToken);

            var ret = variants.Select(e => new ResponseGetProductSizeDto
            {
                Size = e.Size, // ⚠️ إذا نوع الحقل بالـ DTO enSize (مش nullable) استعملي e.Size!.Value
                Quantity = e.Quantity,
                IsFound = e.IsFoundProduct
            }).ToList();

            return Result<List<ResponseGetProductSizeDto>>.Success(ret);
        }

        // ------------------------------------------------------------------
        // تعديل كمية مقاس. productSizeId = ProductVariant.Id
        // ------------------------------------------------------------------
        public async Task<Result<ResponseGetProductSizeDto>> UpdateQuantityAsync(string userId, int productSizeId, RequestUpdateProductSizeDto request)
        {
            var variant = await _productVariantRepository.GetByIdAsync(productSizeId);
            if (variant == null)
                return Result<ResponseGetProductSizeDto>.NotFound("العنصر غير موجود");

            var product = await _productRepository.GetByIdAsync(variant.ProductId);
            if (product == null)
                return Result<ResponseGetProductSizeDto>.NotFound("المنتج غير موجود");

            var check = await CheckOwnerAsync(userId, product);
            if (!check.IsSuccess)
                return Result<ResponseGetProductSizeDto>.BadRequest("المستخدم ليس صاحب المتجر");

            if (request.Quantity < 0)
                return Result<ResponseGetProductSizeDto>.BadRequest("الكمية يجب ان تكون اكبر او يساوي 0");

            variant.Quantity = request.Quantity;
            await _productVariantRepository.SaveChangesAsync();

            return Result<ResponseGetProductSizeDto>.Success(new ResponseGetProductSizeDto
            {
                Size = variant.Size,
                Quantity = variant.Quantity,
                IsFound = variant.IsFoundProduct
            });
        }

        // ------------------------------------------------------------------
        // حذف مقاس (Soft delete)
        // ------------------------------------------------------------------
        public async Task<Result> DeleteProductSizeAsync(string userId, int productSizeId)
        {
            var variant = await _productVariantRepository.GetByIdAsync(productSizeId);
            if (variant == null)
                return Result.NotFound("العنصر غير موجود");

            var product = await _productRepository.GetByIdAsync(variant.ProductId);
            if (product == null)
                return Result.NotFound("المنتج غير موجود");

            var check = await CheckOwnerAsync(userId, product);
            if (!check.IsSuccess)
                return Result.BadRequest("المستخدم ليس صاحب المتجر");

            variant.IsDeleted = true;
            await _productVariantRepository.SaveChangesAsync();
            return Result.Success("تم الحذف بنجاح");
        }
    }
}