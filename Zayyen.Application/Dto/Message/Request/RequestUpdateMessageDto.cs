using System.ComponentModel.DataAnnotations;

namespace Zayyen.Application.Dto.Message.Request
{
    public class RequestUpdateMessageDto
    {
        [Required]
        public int ComplaintId { get; set; }

        [Required]
        public int MessageId { get; set; }

        [Required]
        public string MessageText { get; set; } = string.Empty;
    }
}