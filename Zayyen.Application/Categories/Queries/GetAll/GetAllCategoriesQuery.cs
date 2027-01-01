using Zayyen.Application.Dto.Category.Response;
using Zayyen.Core.Entity;
using Microsoft.EntityFrameworkCore;

namespace Zayyen.Application.Categories.Queries.GetAll;

public class GetAllCategoriesQuery : IRequest<Result<List<ResponseCategory>>>
{
}
