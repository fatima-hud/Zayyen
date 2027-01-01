
namespace Zayyen.Application.Categories.Commands.Delete;

public class DeleteCategoryCommand : IRequest<Result>
{
    public int CategoryId { get; set; }
}
