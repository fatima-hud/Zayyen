namespace Zayyen.Core.Entity
{
    public class Message
    {
        public int Id { get; set; }
        public int ComplaintId { get; set; }
        public string SenderId { get; set; } = null!;
        public string MessageText { get; set; } = string.Empty;
        public DateTime SentAt { get; set; }
        public bool IsRead { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsEdited { get; set; }
        public Complaint Complaint { get; set; } = null!;
        public User Sender { get; set; } = null!;
    }
}