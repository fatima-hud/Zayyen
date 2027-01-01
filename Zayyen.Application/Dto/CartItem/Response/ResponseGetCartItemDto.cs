namespace Zayyen.Application.Dto.CartItem.Response
{
    public class ResponseGetCartItemDto
    {
        public int CartItemId { get; set; }

        public int ProductVariantId { get; set; }

        public int StoreId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public int ProductId { get; set; }

        public string ProductImage { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public decimal? PriceAfterDiscount { get; set; }

        public enSize? Size { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;
    }
}