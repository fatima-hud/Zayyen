using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.ProductColors.Commands.DeleteProductColorCommand;

public sealed class DeleteProductColorCommandHandler : IRequestHandler<DeleteProductColorCommand, Result>
{
    private readonly IProductImageRepository _productImageRepository;
    private readonly IProductVariantRepository _productVariantRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public DeleteProductColorCommandHandler(IProductImageRepository productImageRepository, IProductVariantRepository productVariantRepository, IStoreRepository storeRepository, UserManager<User> userManager, ICurrentUserService currentUserService)
    {
        _productImageRepository = productImageRepository;
        _productVariantRepository = productVariantRepository;
        _storeRepository = storeRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(DeleteProductColorCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if(userId is null)
        {
            return Result.UnAuthorized("المستخدم غير مصرح له");
        }
        var user=await _userManager.FindByIdAsync(userId);
        if (user == null )
            return Result.NotFound("المستخدم غير موجود");
        if (user.IsBanned)
            return Result.BadRequest("المستخدم محظور");

        var store = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId,cancellationToken);
        if (store == null)
            return Result.NotFound("المتجر غير موجود");

        var image = await _productImageRepository.GetWithProductAsync(request.ProductImageId);
        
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
