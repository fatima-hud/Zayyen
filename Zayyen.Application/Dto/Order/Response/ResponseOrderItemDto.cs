namespace Zayyen.Application.Dto.Order.Response
{
    public class ResponseOrderItemDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string UserId { get; set; } = string.Empty;

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public enSize? Size { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHex { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Image { get; set; } = string.Empty;

        public int StoreId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public ItemFulfillmentStatus FulfillmentStatus { get; set; }
    }
}