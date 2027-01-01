using Zayyen.Application.Dto.StoreCategory.Response;

namespace Zayyen.Application.StoreCategories.Queries.GetMine;

public class GetMyStoreCategoriesQuery : IRequest<Result<List<ResponseGetStoreCategoryDto>>>
{
    public int StoreId { get; set; }
}
