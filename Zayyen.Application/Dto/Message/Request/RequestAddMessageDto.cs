using System.ComponentModel.DataAnnotations;

namespace Zayyen.Application.Dto.Message.Request
{
    public class RequestAddMessageDto
    {
        [Required]
        public int ComplaintId { get; set; }

        [Required]
        public string MessageText { get; set; } = string.Empty;
    }
}