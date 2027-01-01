using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Messages.Commands.Update;

public class UpdateMessageCommand : IRequest<Result<ResponseUpdateMessageDto>>
{
    public int ComplaintId { get; set; }
    public int MessageId { get; set; }
    public string MessageText { get; set; } = string.Empty;
}
