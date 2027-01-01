using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Messages.Queries.GetByComplaint;

public class GetComplaintMessagesQuery : IRequest<Result<List<ResponseGetMessageDto>>>
{
    public int ComplaintId { get; set; }
}
