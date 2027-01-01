namespace Zayyen.Application.Dto.Message.Response
{
    public class ResponseMessageDto
    {
        public int Id { get; set; }

        public int ComplaintId { get; set; }

        public string SenderId { get; set; } = string.Empty;

        public string SenderName { get; set; } = string.Empty;

        public string? SenderImageUrl { get; set; }

        public string ReceiverId { get; set; } = string.Empty;

        public string MessageText { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }
    }
}