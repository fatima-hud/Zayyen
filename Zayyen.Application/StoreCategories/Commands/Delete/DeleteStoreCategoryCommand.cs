
namespace Zayyen.Application.StoreCategories.Commands.Delete;

public class DeleteStoreCategoryCommand : IRequest<Result>
{
    public int StoreCategoryId { get; set; }
}
