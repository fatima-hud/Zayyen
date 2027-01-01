using Zayyen.Application.Dto.ProductSize.Response;
using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.ProductSizes.Commands.UpdateQuantity;

public class UpdateProductSizeQuantityCommandHandler : IRequestHandler<UpdateProductSizeQuantityCommand, Result<ResponseGetProductSizeDto>>
{
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly IProductRepository _productRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public UpdateProductSizeQuantityCommandHandler(
        IProductVariantRepository productVariantRepository,
        IStoreRepository storeRepository,
        IProductRepository productRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _productVariantRepository = productVariantRepository;
        _storeRepository = storeRepository;
        _productRepository = productRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseGetProductSizeDto>> Handle(UpdateProductSizeQuantityCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseGetProductSizeDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var variant = await _productVariantRepository.GetByIdAsync(request.ProductVariantId,cancellationToken);
        if (variant == null)
            return Result<ResponseGetProductSizeDto>.NotFound("العنصر غير موجود");

        var product = await _productRepository.GetByIdAsync(variant.ProductId,cancellationToken);
        if (product == null)
            return Result<ResponseGetProductSizeDto>.NotFound("المنتج غير موجود");

        var check = await CheckOwnerAsync(userId, product,cancellationToken);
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

    private async Task<Result> CheckOwnerAsync(string userId, Product product,CancellationToken cancellationToken)
    {
        var store = await _storeRepository.GetByIdAsync(product.StoreId,cancellationToken);
        if (store == null) return Result.NotFound("المتجر غير موجود");
        var admin = await _userManager.FindByIdAsync(userId);
        if (admin == null || admin.IsDeleted) return Result.BadRequest("المستخدم غير موجود");
        if (store.OwnerId == null || store.OwnerId != userId)
            return Result.BadRequest("المستخدم ليس صاحب المتجر");
        return Result.Success("ok");
    }
}
