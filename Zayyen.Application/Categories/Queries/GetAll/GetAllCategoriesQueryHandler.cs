using Zayyen.Application.Dto.Category.Response;
using Zayyen.Core.Entity;
using Microsoft.EntityFrameworkCore;

namespace Zayyen.Application.Categories.Queries.GetAll;

public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, Result<List<ResponseCategory>>>
{
    private readonly ICategoryRepository _repository;

    public GetAllCategoriesQueryHandler(
        ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<List<ResponseCategory>>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken)
    {
        var categories = await _repository.GetTableNoTracking().ToListAsync(cancellationToken);
        var ret = new List<ResponseCategory>();
        if (categories.Count == 0)
        {
            return Result<List<ResponseCategory>>.Success(ret);
        }

        ret = categories.Select(e => new ResponseCategory
        {
            Id = e.Id,
            Name = e.Name,
        }).ToList();

        return Result<List<ResponseCategory>>.Success(ret);

    }
}
