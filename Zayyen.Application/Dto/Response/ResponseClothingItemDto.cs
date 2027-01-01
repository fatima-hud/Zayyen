namespace Zayyen.Application.Dto.Response
{
    public class ResponseClothingItemDto
    {
        public int Id { get; set; }

        public int productId { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;
    }
}