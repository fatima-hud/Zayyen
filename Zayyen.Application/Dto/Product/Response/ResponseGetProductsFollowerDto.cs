namespace Zayyen.Application.Dto.Product.Response
{
    public class ResponseGetProductsFollowerDto
    {
        public int Id { get; set; }

        public int StoreId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int CategoryId { get; set; }

        public double Rating { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public DateTime? DiscountStartDate { get; set; }

        public DateTime? DiscountEndDate { get; set; }

        public decimal? PriceAfterDiscount { get; set; }

        public string Image { get; set; } = string.Empty;
    }
}