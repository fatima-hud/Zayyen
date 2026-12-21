using Zayyen.Application.Dto.Message.Request;
using Zayyen.Application.Dto.Message.Response;
namespace Zayyen.Application.Services.Messages
{
    public interface IMessageService
    {
        Task<Result<ResponseMessageDto>> SendMessageAsync(string SenderId, RequestAddMessageDto request,CancellationToken cancellationToken);
        Task<Result<ResponseRemoveMessageDto>> RemoveMessageAsync(string SenderId, RequestRemoveMessageDto request, CancellationToken cancellationToken);
        Task<Result<ResponseUpdateMessageDto>> UpdateMessageAsync(string SenderId, RequestUpdateMessageDto request, CancellationToken cancellationToken);
        Task<Result<int>> UpdateReadMessageAsync(string SenderId, RequestUpdateReadMessageDto request);
        Task<Result<List<ResponseGetMessageDto>>> GetMessagesByComplaintIdAsync(string userId, int complaintId);
    }
}
