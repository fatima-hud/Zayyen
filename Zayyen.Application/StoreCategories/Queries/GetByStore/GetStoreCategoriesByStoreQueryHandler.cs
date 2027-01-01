using Zayyen.Application.Dto.StoreCategory.Response;

namespace Zayyen.Application.StoreCategories.Queries.GetByStore;

public class GetStoreCategoriesByStoreQueryHandler : IRequestHandler<GetStoreCategoriesByStoreQuery, Result<List<ResponseGetStoreCategoryDto>>>
{
    private readonly IStoreCategoryRepository _storeCategoryRepository;
    private readonly IStoreRepository _storeRepository;

    public GetStoreCategoriesByStoreQueryHandler(
        IStoreCategoryRepository storeCategoryRepository,
        IStoreRepository storeRepository)
    {
        _storeCategoryRepository = storeCategoryRepository;
        _storeRepository = storeRepository;
    }

    public async Task<Result<List<ResponseGetStoreCategoryDto>>> Handle(GetStoreCategoriesByStoreQuery request, CancellationToken cancellationToken)
    {
        var store = await _storeRepository.GetByIdAsync(request.StoreId,cancellationToken);
        if (store == null)
        {
            return Result<List<ResponseGetStoreCategoryDto>>.NotFound("متجر غير موجود");
        }
        if (!store.IsActive)
        {
            return Result<List<ResponseGetStoreCategoryDto>>.BadRequest("متجر غير نشط");
        }

        var ret = new List<ResponseGetStoreCategoryDto>();
        var storeCategories = await _storeCategoryRepository.GetAllStoreCategoryAsync(store.Id,cancellationToken);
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
