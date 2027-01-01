namespace Zayyen.Application.Dto.RequestStore.Response
{
    public class ResponseApprovedStoreRequestDto
    {
        public int RequestId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public enStoreStatus status { get; set; }

        public DateTime ApprovedAt { get; set; }
    }
}