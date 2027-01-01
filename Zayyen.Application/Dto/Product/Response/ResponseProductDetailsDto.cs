using Zayyen.Application.Dto.ClothingItem.Response;

namespace Zayyen.Application.Dto.Product.Response
{
    public class ResponseProductDetailsDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int StoreId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public double Rating { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public DateTime? DiscountStartDate { get; set; }

        public DateTime? DiscountEndDate { get; set; }

        public decimal? PriceAfterDiscount { get; set; }

        public string Image { get; set; } = string.Empty;

        public enOccasion Occasion { get; set; }

        public List<ResponseGetAllSizeDto>? Sizes { get; set; }

        public List<ResponseGetAllColorDto>? Colors { get; set; }
    }
}