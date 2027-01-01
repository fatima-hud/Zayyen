namespace Zayyen.Application.Dto.Message.Response
{
    public class ResponseUpdateMessageDto
    {
        public int ComplaintId { get; set; }

        public int MessageId { get; set; }

        public string MessageText { get; set; } = string.Empty;

        public bool IsEdited { get; set; }

        public DateTime UpdatedAt { get; set; }

        public string ReceiverId { get; set; } = string.Empty;
    }
}