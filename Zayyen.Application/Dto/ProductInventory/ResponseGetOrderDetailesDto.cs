namespace Zayyen.Application.Dto.ProductInventory
{
    public class ResponseGetOrderDetailesDto
    {
        public int ProductId { get; set; }

        public string Image { get; set; } = string.Empty;

        public int NumberOfSales { get; set; }

        public decimal Price { get; set; }

        public int RemainingQuantity { get; set; }

        public enSize? Size { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;
    }
}