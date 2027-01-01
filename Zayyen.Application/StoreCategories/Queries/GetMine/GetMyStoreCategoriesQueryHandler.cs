using Zayyen.Application.Dto.StoreCategory.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.StoreCategories.Queries.GetMine;

public class GetMyStoreCategoriesQueryHandler : IRequestHandler<GetMyStoreCategoriesQuery, Result<List<ResponseGetStoreCategoryDto>>>
{
    private readonly IStoreCategoryRepository _storeCategoryRepository;
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetMyStoreCategoriesQueryHandler(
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

    public async Task<Result<List<ResponseGetStoreCategoryDto>>> Handle(GetMyStoreCategoriesQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetStoreCategoryDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<List<ResponseGetStoreCategoryDto>>.NotFound("مستخدم غير موجود");
        }

        var store = await _storeRepository.GetStoreByAdminAsync(userId,request.StoreId,cancellationToken);
        if (store == null)
        {
            return Result<List<ResponseGetStoreCategoryDto>>.NotFound("متجر غير موجود");
        }
        if (!store.IsActive)
        {
            return Result<List<ResponseGetStoreCategoryDto>>.BadRequest("متجر غير نشط");
        }

        var storeCategories = await _storeCategoryRepository.GetAllStoreCategoryAsync(store.Id,cancellationToken);
        var ret = new List<ResponseGetStoreCategoryDto>();
        if (storeCategories == null || storeCategories.Count == 0)
        {
            return Result<List<ResponseGetStoreCategoryDto>>.Success(ret);
        }

        ret = storeCategories.Select(sc => new ResponseGetStoreCategoryDto
        {
            Id = sc.Id,
            StoreId = sc.StoreId,
            CategoryId = sc.CategoryId,
            CreatedAt = sc.CreatedAt
        }).ToList();

        return Result<List<ResponseGetStoreCategoryDto>>.Success(ret);

    }
}
