using System.ComponentModel.DataAnnotations;

namespace Zayyen.Application.Dto.Complaint.Request
{
    public class RequestAddComplaintDto
    {

        public int StoreId { get; set; }
        [Required]
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
