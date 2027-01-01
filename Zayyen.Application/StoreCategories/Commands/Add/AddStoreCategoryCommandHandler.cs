using Zayyen.Application.Dto.StoreCategory.Response;
using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.StoreCategories.Commands.Add;

public class AddStoreCategoryCommandHandler : IRequestHandler<AddStoreCategoryCommand, Result<ResponseGetStoreCategoryDto>>
{
    private readonly IStoreCategoryRepository _storeCategoryRepository;
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ICurrentUserService _currentUserService;

    public AddStoreCategoryCommandHandler(
        IStoreCategoryRepository storeCategoryRepository,
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        ICategoryRepository categoryRepository,
        ICurrentUserService currentUserService)
    {
        _storeCategoryRepository = storeCategoryRepository;
        _userManager = userManager;
        _storeRepository = storeRepository;
        _categoryRepository = categoryRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseGetStoreCategoryDto>> Handle(AddStoreCategoryCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseGetStoreCategoryDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result<ResponseGetStoreCategoryDto>.NotFound("مستخدم غير موجود");
        }

        var store = await _storeRepository.GetStoreByAdminAsync(userId,request.StoreId,cancellationToken);
        if (store == null)
        {
            return Result<ResponseGetStoreCategoryDto>.NotFound("متجر غير موجود");
        }
        if (!store.IsActive)
        {
            return Result<ResponseGetStoreCategoryDto>.BadRequest("متجر غير نشط");
        }

        var isSuperAdmin = await _userManager.IsInRoleAsync(user, "SuperAdmin");
        if (store.OwnerId != userId && !isSuperAdmin)
        {
            return Result<ResponseGetStoreCategoryDto>.BadRequest("مستخدم غير مصرح");
        }

    
        var category = await _categoryRepository.GetByIdAsync(request.CategoryId,cancellationToken);
        if (category == null)
        {
            return Result<ResponseGetStoreCategoryDto>.NotFound("فئة غير موجودة");
        }

        var isCategoryExist = await _storeCategoryRepository.IsCategoryExistByStoreAsync(store.Id, request.CategoryId,cancellationToken);
        if (isCategoryExist)
        {
            return Result<ResponseGetStoreCategoryDto>.BadRequest("الفئة موجودة مسبقا في هذا المتجر");
        }

        var storeCategory = new StoreCategory
        {
            StoreId = store.Id,
            CategoryId = request.CategoryId,
            CreatedAt = DateTime.UtcNow
        };

        await _storeCategoryRepository.AddAsync(storeCategory,cancellationToken);

        var res = new ResponseGetStoreCategoryDto
        {
            Id = storeCategory.Id,
            StoreId = storeCategory.StoreId,
            CategoryId = storeCategory.CategoryId,
            CreatedAt = storeCategory.CreatedAt
        };

        return Result<ResponseGetStoreCategoryDto>.Success(res);

    }
}
