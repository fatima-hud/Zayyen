using Zayyen.Application.Services.CurrentUserService;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, Result>
{
    private readonly IProductRepository _productRepository;
    private readonly IStoreRepository _storeRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public DeleteProductCommandHandler(
        IProductRepository productRepository,
        IStoreRepository storeRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _productRepository = productRepository;
        _storeRepository = storeRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(DeleteProductCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;

        if (string.IsNullOrEmpty(userId))
            return Result.UnAuthorized("المستخدم غير مسجل الدخول");

        var product = await _productRepository.GetByIdAsync(request.ProductId, cancellationToken);

        if (product == null)
            return Result.NotFound("منتج غير موجود");

        if (product.IsDeleted)
            return Result.BadRequest("المنتج محذوف مسبقاً");

        var user = await _userManager.FindByIdAsync(userId);

        if (user == null || user.IsDeleted)
            return Result.BadRequest("المستخدم غير موجود");

        var store = await _storeRepository.GetByIdAsync(product.StoreId, cancellationToken);

        if (store == null)
            return Result.NotFound("متجر غير موجود");

        if (store.OwnerId != userId)
            return Result.UnAuthorized("هذا المستخدم ليس صاحب المتجر");

        product.IsDeleted = true;
        product.DeletedAt = DateTime.UtcNow;

        await _productRepository.UpdateAsync(product, cancellationToken);

        return Result.Success();
    }
}