namespace Zayyen.Application.Dto.ClothingItem.Response
{
    public class ResponseGetAllColorDto
    {
        public int Id { get; set; }

        public string Color { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        public bool IsFoundProduct { get; set; }
    }
}