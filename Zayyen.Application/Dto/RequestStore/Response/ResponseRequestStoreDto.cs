namespace Zayyen.Application.Dto.RequestStore.Response
{
    public class ResponseRequestStoreDto
    {
        public int RequestId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public enStoreStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}