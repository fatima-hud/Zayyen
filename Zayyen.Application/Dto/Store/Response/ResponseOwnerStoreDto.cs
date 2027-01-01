namespace Zayyen.Application.Dto.Store.Response
{
    public class ResponseOwnerStoreDto
    {
        public int Id { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public string StorePhoneNumber { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public string StoreEmail { get; set; } = string.Empty;

        public string Logo { get; set; } = string.Empty;

        public string FeaturedImage { get; set; } = string.Empty;

        public TimeSpan WorkingHoursStart { get; set; }

        public TimeSpan WorkingHoursEnd { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? ApprovedAt { get; set; }

        public DateTime? RejectedAt { get; set; }

        public string? Note { get; set; }

        public enStoreStatus StoreStatus { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAt { get; set; }

        public bool IsActive { get; set; }

        public double? Longitude { get; set; }

        public double? Latitude { get; set; }
    }
}