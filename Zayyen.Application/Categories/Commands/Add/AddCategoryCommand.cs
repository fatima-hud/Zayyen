using Zayyen.Application.Dto.Category.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Categories.Commands.Add;

public class AddCategoryCommand : IRequest<Result<ResponseCategory>>
{
    public string Name { get; set; } = string.Empty;
}
