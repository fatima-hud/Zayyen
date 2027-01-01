using Zayyen.Application.Dto.RequestStore.Response;

namespace Zayyen.Application.SuperAdmins.Commands.ApproveStoreRequest
{
    public class ApproveStoreRequestCommand : IRequest<Result<ResponseApprovedStoreRequestDto>>
    {
        public int RequestId { get; set; }
    }
}
