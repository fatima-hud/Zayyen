namespace Zayyen.Application.Dto.Complaint.Response
{
    public class ResponseGetComplaintByUserDto
    {
        public int ComplaintId { get; set; }

        public int StoreId { get; set; }

        public string? StoreName { get; set; }

        public string? StoreLogo { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public int NumberOfUnReadMessage { get; set; }

        public DateTime? LastMessageAt { get; set; }
    }
}