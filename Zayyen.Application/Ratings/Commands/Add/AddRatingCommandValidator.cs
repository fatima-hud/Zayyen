using FluentValidation;

namespace Zayyen.Application.Ratings.Commands.Add;

public class AddRatingCommandValidator : AbstractValidator<AddRatingCommand>
{
    public AddRatingCommandValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("معرّف المنتج غير صالح");
        RuleFor(x => x.RatingValue).InclusiveBetween(1, 5).When(x => x.RatingValue.HasValue).WithMessage("التقييم يجب يكون بين 1 و 5");
    }
}
