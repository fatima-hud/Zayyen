namespace Zayyen.Application.Dto.Store.Response
{
    public class ResponseStoreDto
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

        public bool IsActive { get; set; }
    }
}