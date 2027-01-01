using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Messages.Commands.MarkAsRead;

public class MarkMessagesAsReadCommand : IRequest<Result<int>>
{
    public int ComplaintId { get; set; }
}
