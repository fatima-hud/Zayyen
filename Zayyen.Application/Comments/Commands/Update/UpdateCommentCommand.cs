using Zayyen.Application.Dto.Comment.Response;

namespace Zayyen.Application.Comments.Commands.Update;

public class UpdateCommentCommand : IRequest<Result<ResponseAddCommentDto>>
{
    public int CommentId { get; set; }
    public string Content { get; set; } = string.Empty;
}
