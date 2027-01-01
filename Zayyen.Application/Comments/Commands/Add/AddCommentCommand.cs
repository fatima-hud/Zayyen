using Zayyen.Application.Dto.Comment.Response;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Comments.Commands.Add;

public class AddCommentCommand : IRequest<Result<ResponseAddCommentDto>>
{
    public int ProductId { get; set; }
    public string Content { get; set; } = string.Empty;
}
