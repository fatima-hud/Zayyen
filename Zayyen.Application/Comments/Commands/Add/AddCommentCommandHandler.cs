using Zayyen.Application.Dto.Comment.Response;
using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Comments.Commands.Add;

public class AddCommentCommandHandler : IRequestHandler<AddCommentCommand, Result<ResponseAddCommentDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IProductRepository _productRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly ICurrentUserService _currentUserService;

    public AddCommentCommandHandler(
        UserManager<User> userManager,
        IProductRepository productRepository,
        ICommentRepository commentRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _productRepository = productRepository;
        _commentRepository = commentRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseAddCommentDto>> Handle(AddCommentCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseAddCommentDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<ResponseAddCommentDto>.NotFound("المستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<ResponseAddCommentDto>.BadRequest("المستخدم محظور");
        }

        var product = await _productRepository.GetByIdAsync(request.ProductId,cancellationToken);
        if (product == null)
        {
            return Result<ResponseAddCommentDto>.NotFound("المنتج غير موجود");
        }
        if (string.IsNullOrWhiteSpace(request.Content))
        {
            return Result<ResponseAddCommentDto>.BadRequest("محتوى التعليق مطلوب");
        }

        var newComment = new Comment
        {
            Content = request.Content.Trim(),
            UserId = userId,
            ProductId = request.ProductId,
            CreatedAt = DateTime.UtcNow,
        };

        await _commentRepository.AddAsync(newComment,cancellationToken);

        var ret = new ResponseAddCommentDto
        {
            CommentId = newComment.Id,
            ProductId = newComment.ProductId,
            UserId = newComment.UserId,
            UserFullName = user.FullName,
            UserImage = user.ProfilePhoto,
            Text = newComment.Content,
            CreatedAt = newComment.CreatedAt,
        };

        return Result<ResponseAddCommentDto>.Success(ret);

    }
}
