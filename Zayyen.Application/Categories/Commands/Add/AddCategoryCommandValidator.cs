using FluentValidation;

namespace Zayyen.Application.Categories.Commands.Add;

public class AddCategoryCommandValidator : AbstractValidator<AddCategoryCommand>
{
    public AddCategoryCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().WithMessage("حقل الاسم مطلوب");
    }
}
