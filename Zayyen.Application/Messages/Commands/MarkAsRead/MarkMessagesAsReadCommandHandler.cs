using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Messages.Commands.MarkAsRead;

public class MarkMessagesAsReadCommandHandler : IRequestHandler<MarkMessagesAsReadCommand, Result<int>>
{
    private readonly UserManager<User> _userManager;
    private readonly IMessageRepository _messageRepository;
    private readonly IComplaintRepository _complaintRepository;
    private readonly ICurrentUserService _currentUserService;

    public MarkMessagesAsReadCommandHandler(
        UserManager<User> userManager,
        IMessageRepository messageRepository,
        IComplaintRepository complaintRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _messageRepository = messageRepository;
        _complaintRepository = complaintRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<int>> Handle(MarkMessagesAsReadCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<int>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<int>.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<int>.BadRequest("مستخدم محظور");
        }

        var complaint = await _complaintRepository.GetByIdAsync(request.ComplaintId, cancellationToken);
        if (complaint == null)
        {
            return Result<int>.NotFound("شكوى غير موجودة");
        }

        var isUserInvolved = complaint.CustomerId == userId || complaint.StoreOwnerId == userId;
        if (!isUserInvolved)
        {
            return Result<int>.BadRequest("انت غير منضم الى هذه المحادثة");
        }

        var messagesCount = await _messageRepository.MarkAsReadAsync(userId, request.ComplaintId);
        return Result<int>.Success(messagesCount, $"تم قراءة {messagesCount} رسالة بنجاح");
    }
}
