namespace Zayyen.Application.Dto.Message.Response
{
    public class ResponseGetMessageDto
    {
        public int Id { get; set; }

        public string SenderId { get; set; } = string.Empty;

        public string SenderName { get; set; } = string.Empty;

        public string? SenderImageUrl { get; set; }

        public string MessageText { get; set; } = string.Empty;

        public DateTime SentAt { get; set; }

        public bool IsRead { get; set; }

        public bool IsEdited { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}