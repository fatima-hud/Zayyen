namespace Zayyen.Core.Entity
{
    public class Cart
    {
        public int Id { get; set; }

        public string UserId { get; set; } = null!;

        public ICollection<CartItem> CartItems { get; set; } = new List<CartItem>();

        public User User { get; set; } = null!;
    }
}
