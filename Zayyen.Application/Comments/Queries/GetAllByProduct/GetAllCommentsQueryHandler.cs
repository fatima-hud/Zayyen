using Zayyen.Application.Dto.Comment.Response;

namespace Zayyen.Application.Comments.Queries.GetAllByProduct;

public class GetAllCommentsQueryHandler : IRequestHandler<GetAllCommentsQuery, Result<List<ResponseGetCommentDto>>>
{
    private readonly IProductRepository _productRepository;
    private readonly ICommentRepository _commentRepository;

    public GetAllCommentsQueryHandler(
        IProductRepository productRepository,
        ICommentRepository commentRepository)
    {
        _productRepository = productRepository;
        _commentRepository = commentRepository;
    }

    public async Task<Result<List<ResponseGetCommentDto>>> Handle(GetAllCommentsQuery request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.ProductId,cancellationToken);
        if (product == null)
        {
            return Result<List<ResponseGetCommentDto>>.NotFound("المنتج غير موجود");
        }
        if (request.PageNumber <= 0)
            request.PageNumber = 1;
        if (request.PageSize <= 0 || request.PageSize > 50)
            request.PageSize = 10;

        var res = await _commentRepository.GetAllCommentByProduct(request.ProductId, request.PageNumber, request.PageSize);
        var ret = res.Select(c => new ResponseGetCommentDto
        {
            CommentId = c.Id,
            UserId = c.UserId,
            UserFullName = c.User.FullName,
            UserImage = c.User.ProfilePhoto,
            Text = c.Content,
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        }).ToList();

        return Result<List<ResponseGetCommentDto>>.Success(ret);

    }
}
