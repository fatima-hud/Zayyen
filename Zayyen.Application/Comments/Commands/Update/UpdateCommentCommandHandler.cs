using Zayyen.Application.Dto.Comment.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Comments.Commands.Update;

public class UpdateCommentCommandHandler : IRequestHandler<UpdateCommentCommand, Result<ResponseAddCommentDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly ICommentRepository _commentRepository;
    private readonly ICurrentUserService _currentUserService;

    public UpdateCommentCommandHandler(
        UserManager<User> userManager,
        ICommentRepository commentRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _commentRepository = commentRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseAddCommentDto>> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseAddCommentDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<ResponseAddCommentDto>.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<ResponseAddCommentDto>.BadRequest("المستخدم محظور");
        }

        var comment = await _commentRepository.GetByIdAsync(request.CommentId,cancellationToken);
        if (comment == null)
        {
            return Result<ResponseAddCommentDto>.NotFound("التعليق غير موجود");
        }
        if (comment.UserId != userId)
        {
            return Result<ResponseAddCommentDto>.BadRequest("غير مصرح لك تعديل هذا التعليق");
        }
        if (string.IsNullOrWhiteSpace(request.Content))
        {
            return Result<ResponseAddCommentDto>.BadRequest("محتوى التعليق مطلوب");
        }

        comment.Content = request.Content.Trim();
        comment.UpdatedAt = DateTime.UtcNow;
        await _commentRepository.UpdateAsync(comment,cancellationToken);

        var ret = new ResponseAddCommentDto
        {
            CommentId = comment.Id,
            ProductId = comment.ProductId,
            UserId = comment.UserId,
            UserFullName = user.FullName,
            UserImage = user.ProfilePhoto,
            Text = comment.Content,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt
        };

        return Result<ResponseAddCommentDto>.Success(ret);

    }
}
