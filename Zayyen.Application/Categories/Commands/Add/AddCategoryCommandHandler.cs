using Zayyen.Application.Dto.Category.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Categories.Commands.Add;

public class AddCategoryCommandHandler : IRequestHandler<AddCategoryCommand, Result<ResponseCategory>>
{
    private readonly ICategoryRepository _repository;

    public AddCategoryCommandHandler(
        ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result<ResponseCategory>> Handle(AddCategoryCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return Result<ResponseCategory>.BadRequest("حقل الاسم مطلوب");
        }

        var name = request.Name.ToLower().Trim();
        if (await _repository.IsCategoryFound(name))
        {
            return Result<ResponseCategory>.BadRequest("الفئة موجودة مسبقا");
        }

        var cat = new Category
        {
            Name = name
        };

        await _repository.AddAsync(cat,cancellationToken);

        var newCategory = new ResponseCategory
        {
            Id = cat.Id,
            Name = cat.Name,
        };

        return Result<ResponseCategory>.Success(newCategory);

    }
}
