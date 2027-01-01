
namespace Zayyen.Application.Comments.Commands.Delete;

public class DeleteCommentCommand : IRequest<Result>
{
    public int CommentId { get; set; }
}
