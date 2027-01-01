using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Messages.Commands.Remove;

public class RemoveMessageCommandHandler : IRequestHandler<RemoveMessageCommand, Result<ResponseRemoveMessageDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IMessageRepository _messageRepository;
    private readonly IComplaintRepository _complaintRepository;
    private readonly ICurrentUserService _currentUserService;

    public RemoveMessageCommandHandler(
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

    public async Task<Result<ResponseRemoveMessageDto>> Handle(RemoveMessageCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseRemoveMessageDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<ResponseRemoveMessageDto>.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<ResponseRemoveMessageDto>.BadRequest("مستخدم محظور");
        }

        var complaint = await _complaintRepository.GetByIdAsync(request.ComplaintId, cancellationToken);
        if (complaint == null)
        {
            return Result<ResponseRemoveMessageDto>.NotFound("شكوى غير موجودة");
        }

        var message = await _messageRepository.GetByIdAsync(request.MessageId, cancellationToken);
        if (message == null)
        {
            return Result<ResponseRemoveMessageDto>.NotFound("رسائل غير موجودة");
        }

        var isMessageExistComplaint = await _messageRepository.IsMessageFoundByComplaintAsync(request.ComplaintId, request.MessageId);
        if (!isMessageExistComplaint)
        {
            return Result<ResponseRemoveMessageDto>.BadRequest("هذه رسالة غير تابعة للشكوى");
        }

        var isUserInvolved = complaint.CustomerId == userId || complaint.StoreOwnerId == userId;
        if (!isUserInvolved)
        {
            return Result<ResponseRemoveMessageDto>.BadRequest("انت غير منضم الى هذه المحادثة");
        }

        var isUserSend = message.SenderId == userId;
        if (!isUserSend)
        {
            return Result<ResponseRemoveMessageDto>.BadRequest("الرسالة ليست لك");
        }

        var ret = new ResponseRemoveMessageDto
        {
            ComplaintId = complaint.Id,
            MessageId = message.Id,
            ReceiverId = complaint.StoreOwnerId == userId ? complaint.CustomerId : complaint.StoreOwnerId
        };

        await _messageRepository.DeleteAsync(message, cancellationToken);
        return Result<ResponseRemoveMessageDto>.Success(ret);
    }
}
