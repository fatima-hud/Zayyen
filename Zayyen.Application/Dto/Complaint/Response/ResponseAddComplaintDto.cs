namespace Zayyen.Application.Dto.Complaint.Response
{
    public class ResponseAddComplaintDto
    {
        public int Id { get; set; }
        public string CustomerId { get; set; } = null!;
        public string CustomerFullName { get; set; } = string.Empty;
        public string CustomerImageUrl { get; set; } = string.Empty;

        public string StoreOwnerId { get; set; } = null!;
        public string StoreName { get; set; } = string.Empty;
        public string? StoreLogoUrl { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }

    }
}
