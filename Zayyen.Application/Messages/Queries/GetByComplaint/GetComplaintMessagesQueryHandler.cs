using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Messages.Queries.GetByComplaint;

public class GetComplaintMessagesQueryHandler : IRequestHandler<GetComplaintMessagesQuery, Result<List<ResponseGetMessageDto>>>
{
    private readonly UserManager<User> _userManager;
    private readonly IMessageRepository _messageRepository;
    private readonly IComplaintRepository _complaintRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetComplaintMessagesQueryHandler(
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

    public async Task<Result<List<ResponseGetMessageDto>>> Handle(GetComplaintMessagesQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetMessageDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<List<ResponseGetMessageDto>>.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<List<ResponseGetMessageDto>>.BadRequest("مستخدم محظور");
        }

        var complaint = await _complaintRepository.GetByIdAsync(request.ComplaintId, cancellationToken);
        if (complaint == null)
        {
            return Result<List<ResponseGetMessageDto>>.NotFound("شكوى غير موجودة");
        }

        var isUserInvolved = complaint.CustomerId == userId || complaint.StoreOwnerId == userId;
        if (!isUserInvolved)
        {
            return Result<List<ResponseGetMessageDto>>.BadRequest("انت غير منضم الى هذه المحادثة");
        }

        var messages = await _messageRepository.GetAllMessageByComplaintIdAsync(request.ComplaintId);
        if (messages == null || messages.Count == 0)
        {
            return Result<List<ResponseGetMessageDto>>.Success(new List<ResponseGetMessageDto>());
        }

        var response = messages.Select(m => new ResponseGetMessageDto
        {
            Id = m.Id,
            SenderImageUrl = m.Sender.ProfilePhoto,
            SenderName = m.Sender.FullName,
            SenderId = m.SenderId,
            MessageText = m.MessageText,
            SentAt = m.SentAt,
            IsRead = m.IsRead,
            IsEdited = m.IsEdited,
            UpdatedAt = m.UpdatedAt
        }).ToList();

        return Result<List<ResponseGetMessageDto>>.Success(response);
    }
}
