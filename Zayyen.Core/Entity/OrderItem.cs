namespace Zayyen.Core.Entity
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int? ProductVariantId { get; set; }
        public ProductVariant? ProductVariant { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public enSize? Size { get; set; }
        public string Color { get; set; } = string.Empty;
        public string ColorHexCode { get; set; } = string.Empty;
        public Order Order { get; set; } = null!;
        public Product Product { get; set; } = null!;
        public ItemFulfillmentStatus FulfillmentStatus { get; set; } = ItemFulfillmentStatus.Pending;
        public DateTime? ReturnedAt { get; set; }
        public bool ReturnedToStore { get; set; }
    }
}