using FluentValidation;

namespace Zayyen.Application.Categories.Commands.Delete;

public class DeleteCategoryCommandValidator : AbstractValidator<DeleteCategoryCommand>
{
    public DeleteCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("معرّف الفئة غير صالح");
    }
}
