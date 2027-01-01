using Zayyen.Application.Dto.RequestStore.Request;
using Zayyen.Application.Dto.RequestStore.Response;

namespace Zayyen.Application.SuperAdmins.Commands.RejectStoreRequest
{
    public class RejectStoreRequestCommand : IRequest<Result<ResponseRejectedStoreRequestDto>>
    {
        public RequestRejectdDto Dto { get; set; } = default!;
    }
}
