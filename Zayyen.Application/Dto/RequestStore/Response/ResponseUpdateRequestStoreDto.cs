namespace Zayyen.Application.Dto.RequestStore.Response
{
    public class ResponseUpdateRequestStoreDto
    {
        public int StoreId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public TimeSpan WorkingHoursStart { get; set; }

        public TimeSpan WorkingHoursEnd { get; set; }
    }
}