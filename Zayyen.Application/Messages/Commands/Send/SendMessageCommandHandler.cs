using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Messages.Commands.Send;

public class SendMessageCommandHandler : IRequestHandler<SendMessageCommand, Result<ResponseMessageDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IMessageRepository _messageRepository;
    private readonly IComplaintRepository _complaintRepository;
    private readonly ICurrentUserService _currentUserService;

    public SendMessageCommandHandler(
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

    public async Task<Result<ResponseMessageDto>> Handle(SendMessageCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseMessageDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var sender = await _userManager.FindByIdAsync(userId);
        if (sender == null || sender.IsDeleted)
            return Result<ResponseMessageDto>.NotFound("مستخدم غير موجود");
        if (sender.IsBanned)
        {
            return Result<ResponseMessageDto>.BadRequest("مستخدم محظور");
        }

        var complaint = await _complaintRepository.GetByIdAsync(request.ComplaintId, cancellationToken);
        if (complaint == null)
            return Result<ResponseMessageDto>.NotFound("شكوى غير موجودة");

        var isUserInvolved = complaint.CustomerId == userId || complaint.StoreOwnerId == userId;
        if (!isUserInvolved)
        {
            return Result<ResponseMessageDto>.BadRequest("انت غير منضم الى هذه المحادثة");
        }

        var message = new Message
        {
            SenderId = userId,
            ComplaintId = request.ComplaintId,
            MessageText = request.MessageText,
            SentAt = DateTime.UtcNow,
            IsRead = false
        };

        await _messageRepository.AddAsync(message, cancellationToken);

        var response = new ResponseMessageDto
        {
            Id = message.Id,
            ComplaintId = message.ComplaintId,
            ReceiverId = complaint.StoreOwnerId == userId ? complaint.CustomerId : complaint.StoreOwnerId,
            SenderId = message.SenderId,
            SenderName = sender.FullName,
            SenderImageUrl = sender.ProfilePhoto,
            MessageText = message.MessageText,
            SentAt = message.SentAt,
            IsRead = message.IsRead
        };

        return Result<ResponseMessageDto>.Success(response);
    }
}
