using FluentValidation;

namespace Zayyen.Application.Comments.Commands.Delete;

public class DeleteCommentCommandValidator : AbstractValidator<DeleteCommentCommand>
{
    public DeleteCommentCommandValidator()
    {
        RuleFor(x => x.CommentId).GreaterThan(0).WithMessage("معرّف التعليق غير صالح");
    }
}
