using Zayyen.Application.Dto.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.Images;

namespace Zayyen.Application.ProductColors.Commands.UpdateCommand;

public sealed class UpdateCommandHandler : IRequestHandler<UpdateCommand, Result<ResponseClothingItemDto>>
{
    private readonly IProductRepository _productRepository;
    private readonly IProductImageRepository _productImageRepository;
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly UserManager<User> _userManager;
    private readonly IImageService _imageService;
    private readonly ICurrentUserService _currentUserService;

    public UpdateCommandHandler(IProductRepository productRepository, IProductImageRepository productImageRepository, IProductVariantRepository productVariantRepository, IStoreRepository storeRepository, UserManager<User> userManager, IImageService imageService, ICurrentUserService currentUserService)
    {
        _productRepository = productRepository;
        _productImageRepository = productImageRepository;
        _productVariantRepository = productVariantRepository;
        _storeRepository = storeRepository;
        _userManager = userManager;
        _imageService = imageService;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseClothingItemDto>> Handle(UpdateCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if(userId is null)
        {
            return Result<ResponseClothingItemDto>.UnAuthorized("user not authorized");
        }
        var productColorId = request.clothItemId;


        var trans = await _productImageRepository.BeginTransactionAsync();
        try
        {
            // productColorId = Id الصورة الرئيسية للون
            var mainImage = await _productImageRepository.GetByIdAsync(productColorId, cancellationToken);
            if (mainImage == null)
            {
                await trans.RollbackAsync();
                return Result<ResponseClothingItemDto>.NotFound("العنصر غير موجود");
            }

            var product = await _productRepository.GetByIdAsync(mainImage.ProductId, cancellationToken);
            if (product == null)
            {
                await trans.RollbackAsync();
                return Result<ResponseClothingItemDto>.NotFound("المنتج غير موجود");
            }

            var store = await _storeRepository.GetByIdAsync(product.StoreId, cancellationToken);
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
                    if (await _productImageRepository.IsProductHasColorAsync(product.Id, newColor, cancellationToken))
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
                var image = await _imageService.UploadImageAsync(request.Image, cancellationToken);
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

            await trans.CommitAsync(cancellationToken);
            return Result<ResponseClothingItemDto>.Success(res);
        }
        catch (Exception ex)
        {
            await trans.RollbackAsync();
            return Result<ResponseClothingItemDto>.Failure($"خطا داخلي {ex.Message}");
        }

    }
}
