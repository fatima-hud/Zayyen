namespace Zayyen.Application.Dto.Message.Response
{
    public class ResponseRemoveMessageDto
    {
        public int ComplaintId { get; set; }

        public int MessageId { get; set; }

        public string ReceiverId { get; set; } = string.Empty;
    }
}