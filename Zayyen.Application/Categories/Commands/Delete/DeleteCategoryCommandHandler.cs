
namespace Zayyen.Application.Categories.Commands.Delete;

public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, Result>
{
    private readonly ICategoryRepository _repository;

    public DeleteCategoryCommandHandler(
        ICategoryRepository repository)
    {
        _repository = repository;
    }

    public async Task<Result> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _repository.GetByIdAsync(request.CategoryId,cancellationToken);
        if (category == null)
        {
            return Result.NotFound("الفئة غير موجودة");
        }

        category.IsDeleted = true;
        category.DeletedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(category,cancellationToken);
        return Result.Success();

    }
}
