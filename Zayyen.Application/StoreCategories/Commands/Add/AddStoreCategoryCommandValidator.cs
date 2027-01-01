using FluentValidation;

namespace Zayyen.Application.StoreCategories.Commands.Add;

public class AddStoreCategoryCommandValidator : AbstractValidator<AddStoreCategoryCommand>
{
    public AddStoreCategoryCommandValidator()
    {
        RuleFor(x => x.CategoryId).GreaterThan(0).WithMessage("بيانات خاطئة");
       
    }
}
  