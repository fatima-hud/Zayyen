using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.ProductSizes.Commands.Delete;

public class DeleteProductSizeCommandHandler : IRequestHandler<DeleteProductSizeCommand, Result>
{
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly IProductRepository _productRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public DeleteProductSizeCommandHandler(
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

    public async Task<Result> Handle(DeleteProductSizeCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result.UnAuthorized("المستخدم غير مسجل الدخول");

        var variant = await _productVariantRepository.GetByIdAsync(request.ProductVariantId,cancellationToken);
        if (variant == null)
            return Result.NotFound("العنصر غير موجود");

        var product = await _productRepository.GetByIdAsync(variant.ProductId,cancellationToken);
        if (product == null)
            return Result.NotFound("المنتج غير موجود");

        var check = await CheckOwnerAsync(userId, product,cancellationToken);
        if (!check.IsSuccess)
            return Result.BadRequest("المستخدم ليس صاحب المتجر");

        variant.IsDeleted = true;
        await _productVariantRepository.SaveChangesAsync();
        return Result.Success("تم الحذف بنجاح");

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
