namespace Zayyen.Application.Dto.RequestStore.Response
{
    public class ResponsePendingStoreDto
    {
        public int Id { get; set; }

        public string OwnerId { get; set; } = string.Empty;

        public string StoreName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string? Logo { get; set; }

        public string? FeaturedImage { get; set; }

        public TimeSpan WorkingHoursStart { get; set; }

        public TimeSpan WorkingHoursEnd { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsActive { get; set; }

        public enStoreStatus StoreStatus { get; set; }
    }
}