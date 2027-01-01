using FluentValidation;

namespace Zayyen.Application.Comments.Commands.Add;

public class AddCommentCommandValidator : AbstractValidator<AddCommentCommand>
{
    public AddCommentCommandValidator()
    {
        RuleFor(x => x.ProductId).GreaterThan(0).WithMessage("معرّف المنتج غير صالح");
        RuleFor(x => x.Content).NotEmpty().WithMessage("محتوى التعليق مطلوب");
    }
}
