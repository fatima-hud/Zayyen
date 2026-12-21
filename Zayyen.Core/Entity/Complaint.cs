namespace Zayyen.Core.Entity
{
    public class Complaint
    {
        public int Id { get; set; }

        public string CustomerId { get; set; } = null!;

        public string StoreOwnerId { get; set; } = null!;

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }

        public User Customer { get; set; } = null!;

        public User StoreOwner { get; set; } = null!;

        public ICollection<Message> Messages { get; set; }=new List<Message>();
    }
}
