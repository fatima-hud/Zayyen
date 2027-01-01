namespace Zayyen.Application.Dto.RequestStore.Response
{
    public class ResponseRejectedStoreRequestDto
    {
        public int RequestId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public enStoreStatus Status { get; set; }

        public DateTime RejectedAt { get; set; }

        public string Note { get; set; } = string.Empty;
    }
}