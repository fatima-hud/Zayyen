using FluentValidation;

namespace Zayyen.Application.StoreCategories.Commands.Delete;

public class DeleteStoreCategoryCommandValidator : AbstractValidator<DeleteStoreCategoryCommand>
{
    public DeleteStoreCategoryCommandValidator()
    {
        RuleFor(x => x.StoreCategoryId).GreaterThan(0).WithMessage("بيانات خاطئة");
    }
}
