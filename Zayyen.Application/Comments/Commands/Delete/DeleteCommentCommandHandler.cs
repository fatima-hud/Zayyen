using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Comments.Commands.Delete;

public class DeleteCommentCommandHandler : IRequestHandler<DeleteCommentCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly IProductRepository _productRepository;
    private readonly ICommentRepository _commentRepository;
    private readonly ICurrentUserService _currentUserService;

    public DeleteCommentCommandHandler(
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

    public async Task<Result> Handle(DeleteCommentCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result.BadRequest("المستخدم محظور");
        }

        var comment = await _commentRepository.GetByIdAsync(request.CommentId,cancellationToken);
        if (comment == null)
        {
            return Result.NotFound("التعليق غير موجود");
        }

        var store = await _productRepository.GetStoreByProductIdAsync(comment.ProductId);
        if (store == null)
        {
            return Result.NotFound("المتجر غير موجود");
        }

        var role = await _userManager.IsInRoleAsync(user, "SuperAdmin");
        if (comment.UserId != userId && store.OwnerId != userId && !role)
        {
            return Result.BadRequest("غير مصرح لك حذف هذا التعليق");
        }

        comment.IsDeleted = true;
        comment.DeletedAt = DateTime.UtcNow;
        await _commentRepository.UpdateAsync(comment,cancellationToken);
        return Result.Success();

    }
}
