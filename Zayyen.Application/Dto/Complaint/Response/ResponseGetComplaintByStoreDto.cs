namespace Zayyen.Application.Dto.Complaint.Response
{
    public class ResponseGetComplaintByStoreDto
    {
        public int ComplaintId { get; set; }

        public string CustomerId { get; set; } = string.Empty;

        public string CustomerFullName { get; set; } = string.Empty;

        public string CustomerImageUrl { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }

        public int NumberOfUnReadMessage { get; set; }
    }
}