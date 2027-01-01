using Zayyen.Application.Dto.StoreCategory.Response;

namespace Zayyen.Application.StoreCategories.Queries.GetByStore;

public class GetStoreCategoriesByStoreQuery : IRequest<Result<List<ResponseGetStoreCategoryDto>>>
{
    public int StoreId { get; set; }
}
