namespace Zayyen.Core.Entity
{
    public class Rating
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public int ProductId { get; set; }

        public int? RatingValue { get; set; }

        public DateTime CreatedAt { get; set; }

        public Product Product { get; set; } = null!;

        public User User { get; set; } = null!;
    }
}
