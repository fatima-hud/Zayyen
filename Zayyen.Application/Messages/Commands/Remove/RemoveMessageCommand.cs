using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Messages.Commands.Remove;

public class RemoveMessageCommand : IRequest<Result<ResponseRemoveMessageDto>>
{
    public int ComplaintId { get; set; }
    public int MessageId { get; set; }
}
