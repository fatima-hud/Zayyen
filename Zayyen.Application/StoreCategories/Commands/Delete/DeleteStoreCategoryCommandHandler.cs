using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.StoreCategories.Commands.Delete;

public class DeleteStoreCategoryCommandHandler : IRequestHandler<DeleteStoreCategoryCommand, Result>
{
    private readonly IStoreCategoryRepository _storeCategoryRepository;
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly ICurrentUserService _currentUserService;

    public DeleteStoreCategoryCommandHandler(
        IStoreCategoryRepository storeCategoryRepository,
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        ICurrentUserService currentUserService)
    {
        _storeCategoryRepository = storeCategoryRepository;
        _userManager = userManager;
        _storeRepository = storeRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(DeleteStoreCategoryCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result.NotFound("مستخدم غير موجود");
        }

        var storeCategory = await _storeCategoryRepository.GetByIdAsync(request.StoreCategoryId, cancellationToken);
        if (storeCategory == null)
        {
            return Result.NotFound("الفئة غير موجودة في هذا المتجر");
        }

        var store = await _storeRepository.GetByIdAsync(storeCategory.StoreId,cancellationToken);
        if (store == null)
        {
            return Result.NotFound("متجر غير موجود");
        }
        if (!store.IsActive)
        {
            return Result.BadRequest("متجر غير نشط");
        }

        var isSuperAdmin = await _userManager.IsInRoleAsync(user, "SuperAdmin");
        if (store.OwnerId != userId && !isSuperAdmin)
        {
            return Result.BadRequest("مستخدم غير مصرح");
        }

        storeCategory.IsDeleted = true;
        storeCategory.DeletedAt = DateTime.UtcNow;
        await _storeCategoryRepository.UpdateAsync(storeCategory, cancellationToken);
        return Result.Success();

    }
}
