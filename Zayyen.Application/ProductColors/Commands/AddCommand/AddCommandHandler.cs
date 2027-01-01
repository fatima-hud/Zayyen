using Zayyen.Application.Dto.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.Images;
using Zayyen.Core.Entity;
namespace Zayyen.Application.ProductColors.Commands.AddCommand;

public sealed class AddCommandHandler : IRequestHandler<AddCommand, Result<ResponseClothingItemDto>>
{
    private readonly IProductImageRepository _productImageRepository;
    private readonly IProductRepository _productRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly IImageService _imageService;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public AddCommandHandler(IProductImageRepository productImageRepository, IProductRepository productRepository, IStoreRepository storeRepository, IImageService imageService, UserManager<User> userManager, ICurrentUserService currentUserService)
    {
        _productImageRepository = productImageRepository;
        _productRepository = productRepository;
        _storeRepository = storeRepository;
        _imageService = imageService;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseClothingItemDto>> Handle(AddCommand request, CancellationToken cancellationToken)
    {
        var trans = await _productImageRepository.BeginTransactionAsync();
        try
        {
            var userId =  _currentUserService.UserId;
            var product = await _productRepository.GetByIdAsync(request.productId,cancellationToken);
            if (product == null)
            {
                await trans.RollbackAsync();
                return Result<ResponseClothingItemDto>.NotFound("المنتج غير موجود");
            }

            var store = await _storeRepository.GetByIdAsync(product.StoreId,cancellationToken);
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

          

            var color = request.Color.ToLower().Trim();
            if (await _productImageRepository.IsProductHasColorAsync(request.productId, color, cancellationToken))
            {
                await trans.RollbackAsync();
                return Result<ResponseClothingItemDto>.BadRequest("لون موجود مسبقا");
            }

            var image = await _imageService.UploadImageAsync(request.Image,cancellationToken);
            if (image == null)
            {
                await trans.RollbackAsync();
                return Result<ResponseClothingItemDto>.BadRequest("لا يمكن رفع الصورة");
            }

            var productImage = new ProductImage
            {
                ProductId = request.productId,
                Color = color,
                ColorHexCode = request.ColorHexCode,
                ImageUrl = image.Value,
                IsMain = true, 
                SortOrder = 0
            };

            await _productImageRepository.AddAsync(productImage, cancellationToken);

            var res = new ResponseClothingItemDto
            {
                Id = productImage.Id,
                productId = request.productId,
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

}
