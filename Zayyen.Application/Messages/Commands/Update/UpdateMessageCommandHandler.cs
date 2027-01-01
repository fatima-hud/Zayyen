using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Messages.Commands.Update;

public class UpdateMessageCommandHandler : IRequestHandler<UpdateMessageCommand, Result<ResponseUpdateMessageDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IMessageRepository _messageRepository;
    private readonly IComplaintRepository _complaintRepository;
    private readonly ICurrentUserService _currentUserService;

    public UpdateMessageCommandHandler(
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

    public async Task<Result<ResponseUpdateMessageDto>> Handle(UpdateMessageCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseUpdateMessageDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<ResponseUpdateMessageDto>.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<ResponseUpdateMessageDto>.BadRequest("مستخدم محظور");
        }

        var complaint = await _complaintRepository.GetByIdAsync(request.ComplaintId, cancellationToken);
        if (complaint == null)
        {
            return Result<ResponseUpdateMessageDto>.NotFound("شكوى غير موجودة");
        }

        var message = await _messageRepository.GetByIdAsync(request.MessageId, cancellationToken);
        if (message == null)
        {
            return Result<ResponseUpdateMessageDto>.NotFound("رسالة غير موجودة");
        }

        var isMessageExistComplaint = await _messageRepository.IsMessageFoundByComplaintAsync(request.ComplaintId, request.MessageId);
        if (!isMessageExistComplaint)
        {
            return Result<ResponseUpdateMessageDto>.BadRequest("رسالة غير تابعة للشكوى");
        }

        var isUserInvolved = complaint.CustomerId == userId || complaint.StoreOwnerId == userId;
        if (!isUserInvolved)
        {
            return Result<ResponseUpdateMessageDto>.BadRequest("انت غير منضم الى هذه المحادثة");
        }

        var isUserSend = message.SenderId == userId;
        if (!isUserSend)
        {
            return Result<ResponseUpdateMessageDto>.BadRequest("رسالة ليست لك");
        }

        if (message.MessageText == request.MessageText)
        {
            return Result<ResponseUpdateMessageDto>.BadRequest("لم يتم إجراء أي تعديل على الرسالة");
        }

        message.MessageText = request.MessageText;
        message.IsEdited = true;
        message.UpdatedAt = DateTime.UtcNow;
        await _messageRepository.UpdateAsync(message, cancellationToken);

        var ret = new ResponseUpdateMessageDto
        {
            ComplaintId = complaint.Id,
            MessageId = message.Id,
            MessageText = message.MessageText,
            UpdatedAt = message.UpdatedAt ?? DateTime.UtcNow,
            IsEdited = message.IsEdited,
            ReceiverId = complaint.StoreOwnerId == userId ? complaint.CustomerId : complaint.StoreOwnerId
        };

        return Result<ResponseUpdateMessageDto>.Success(ret, "تم تعديل الرسالة بنجاح");
    }
}
