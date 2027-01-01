using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Messages.Commands.Send;

public class SendMessageCommand : IRequest<Result<ResponseMessageDto>>
{
    public int ComplaintId { get; set; }
    public string MessageText { get; set; } = string.Empty;
}
