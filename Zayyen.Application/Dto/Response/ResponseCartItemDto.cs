namespace Zayyen.Application.Dto.Response
{
    public class ResponseCartItemDto
    {
        public int CartId { get; set; }

        public int StoreId { get; set; }

        public int ProductId { get; set; }

        public string ProductImage { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public decimal PriceAfterDiscount { get; set; }

        public enSize? Size { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;
    }
}