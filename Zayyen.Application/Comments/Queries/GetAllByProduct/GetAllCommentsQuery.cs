using Zayyen.Application.Dto.Comment.Response;

namespace Zayyen.Application.Comments.Queries.GetAllByProduct;

public class GetAllCommentsQuery : IRequest<Result<List<ResponseGetCommentDto>>>
{
    public int ProductId { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
}
