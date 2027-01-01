namespace Zayyen.Application.Dto.RequestStore.Request
{
    public class RequestRejectdDto
    {
        public int RequestId { get; set; }

        public string RejectionReason { get; set; } = string.Empty;
    }
}