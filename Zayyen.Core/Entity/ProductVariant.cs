namespace Zayyen.Core.Entity
{
    public class ProductVariant
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;

        public enSize? Size { get; set; }

        public int Quantity { get; set; }

        public bool IsFoundProduct => Quantity > 0;

        public bool IsDeleted { get; set; }

        public Product Product { get; set; } = null!;

        public ICollection<CartItem> CartItems { get; set; }
            = new List<CartItem>();

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }
}
