using FluentValidation;

namespace Zayyen.Application.Comments.Commands.Update;

public class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
{
    public UpdateCommentCommandValidator()
    {
        RuleFor(x => x.CommentId).GreaterThan(0).WithMessage("معرّف التعليق غير صالح");
        RuleFor(x => x.Content).NotEmpty().WithMessage("محتوى التعليق مطلوب");
    }
}
