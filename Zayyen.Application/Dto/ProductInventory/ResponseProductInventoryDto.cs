namespace Zayyen.Application.Dto.ProductInventory
{
    public class ResponseProductInventoryDto
    {
        public int ProductId { get; set; }

        public int NumberOfSales { get; set; }

        public decimal Price { get; set; }

        public int RemainingQuantity { get; set; }

        public enSize Size { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;
    }
}