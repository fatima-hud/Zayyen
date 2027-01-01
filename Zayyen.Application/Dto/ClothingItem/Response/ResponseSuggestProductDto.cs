namespace Zayyen.Application.Dto.ClothingItem.Response
{
    public class ResponseSuggestProductDto
    {
        public int ProductId { get; set; }

        public int ProductVariantId { get; set; }

        public int StoreId { get; set; }

        public string StoreName { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public string? Name { get; set; }

        public string Color { get; set; } = string.Empty;

        public enGender Gender { get; set; }

        public enSeason Season { get; set; }

        public enOccasion Occasion { get; set; }

        public enType Type { get; set; }

        public decimal Price { get; set; }

        public decimal? PriceAfterDiscount { get; set; }

        public double? RatingValue { get; set; }

        public string Slot { get; set; } = string.Empty;
    }
}