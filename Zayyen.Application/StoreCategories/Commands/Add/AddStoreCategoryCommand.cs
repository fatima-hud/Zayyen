using Zayyen.Application.Dto.StoreCategory.Response;

namespace Zayyen.Application.StoreCategories.Commands.Add;

public class AddStoreCategoryCommand : IRequest<Result<ResponseGetStoreCategoryDto>>
{
    public int CategoryId { get; set; }
    public int StoreId { get; set; }
}
