using Zayyen.Application.Dto.Comment.Request;
using Zayyen.Application.Dto.Comment.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.Comments
 {
    public interface ICommentService
     {
        Task <Result <ResponseAddCommentDto >> AddAsync(string userId, RequestAddCommentDto request,CancellationToken cancellationToken=default);
        Task <Result <List <ResponseGetCommentDto >>> GetAllAsync(RequestGetAllCommentDto request);
        Task <Result > DeleteAsync(string userId, int commentId,CancellationToken cancellationToken=default);
        Task <Result <ResponseAddCommentDto >> UpdateAsync(string userId, RequestUpdateCommentDto request, CancellationToken cancellationToken = default);
    }
}
