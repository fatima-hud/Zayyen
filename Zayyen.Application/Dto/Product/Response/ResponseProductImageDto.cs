namespace Zayyen.Application.Dto.Product.Response
{
    public class ResponseProductImageDto
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;

        public string ImageUrl { get; set; } = string.Empty;

        public bool IsMain { get; set; }

        public int SortOrder { get; set; }
    }
}