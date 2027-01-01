using Zayyen.Application.Dto.ProductSize.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Core.Entity;

namespace Zayyen.Application.ProductSizes.Commands.Add;

public class AddProductSizesCommandHandler : IRequestHandler<AddProductSizesCommand, Result<List<ResponseGetProductSizeDto>>>
{
    private readonly IProductImageRepository _productImageRepository;
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly IProductRepository _productRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public AddProductSizesCommandHandler(
        IProductImageRepository productImageRepository,
        IProductVariantRepository productVariantRepository,
        IStoreRepository storeRepository,
        IProductRepository productRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _productImageRepository = productImageRepository;
        _productVariantRepository = productVariantRepository;
        _storeRepository = storeRepository;
        _productRepository = productRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseGetProductSizeDto>>> Handle(AddProductSizesCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetProductSizeDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var colorImage = await _productImageRepository.GetByIdAsync(request.ProductImageId, cancellationToken);
        if (colorImage == null)
            return Result<List<ResponseGetProductSizeDto>>.NotFound("اللون غير موجود");

        var product = await _productRepository.GetByIdAsync(colorImage.ProductId, cancellationToken);
        if (product == null)
            return Result<List<ResponseGetProductSizeDto>>.NotFound("المنتج غير موجود");

        var check = await CheckOwnerAsync(userId, product, cancellationToken);
        if (!check.IsSuccess)
            return Result<List<ResponseGetProductSizeDto>>.BadRequest("المستخدم ليس صاحب المتجر");

        if (request.Sizes == null || request.Sizes.Count == 0)
            return Result<List<ResponseGetProductSizeDto>>.BadRequest("يجب ادخال القياسات");

        if (request.Sizes.Any(e => e.Quantity <= 0))
            return Result<List<ResponseGetProductSizeDto>>.BadRequest("الكمية يجب ان تكون اكبر من 0");

        var sizes = request.Sizes.Select(e => e.Size).Distinct().ToList();
        if (sizes.Count != request.Sizes.Count)
            return Result<List<ResponseGetProductSizeDto>>.BadRequest("يوجد قياسات مكررة");

        foreach (var size in sizes)
        {
            if (product.Type != enType.Shoes && IsShoeSize(size))
                return Result<List<ResponseGetProductSizeDto>>.BadRequest("لا يمكن اضافة هذا المقاس للملابس");
            if (product.Type == enType.Shoes && !IsShoeSize(size))
                return Result<List<ResponseGetProductSizeDto>>.BadRequest("لا يمكن اضافة هذا المقاس للاحذية");
        }

        foreach (var item in request.Sizes)
        {
            if (await _productVariantRepository.ExistsAsync(product.Id, colorImage.Color, item.Size))
                return Result<List<ResponseGetProductSizeDto>>.BadRequest("المنتج متوفر مسبقا");
        }

        var variants = request.Sizes.Select(e => new ProductVariant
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

    private static bool IsShoeSize(enSize size) =>
        size == enSize.Shoe36 || size == enSize.Shoe37 || size == enSize.Shoe38 ||
        size == enSize.Shoe39 || size == enSize.Shoe40 || size == enSize.Shoe41 ||
        size == enSize.Shoe42 || size == enSize.Shoe43 || size == enSize.Shoe44 ||
        size == enSize.Shoe45;

    // فحص مشترك: المستخدم فعّال وصاحب متجر المنتج
    private async Task<Result> CheckOwnerAsync(string userId, Product product, CancellationToken cancellationToken)
    {
        var store = await _storeRepository.GetByIdAsync(product.StoreId, cancellationToken);
        if (store == null) return Result.NotFound("المتجر غير موجود");
        var admin = await _userManager.FindByIdAsync(userId);
        if (admin == null || admin.IsDeleted) return Result.BadRequest("المستخدم غير موجود");
        if (store.OwnerId == null || store.OwnerId != userId)
            return Result.BadRequest("المستخدم ليس صاحب المتجر");
        return Result.Success("ok");
    }
}
