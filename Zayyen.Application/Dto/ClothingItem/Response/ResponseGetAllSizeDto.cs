namespace Zayyen.Application.Dto.ClothingItem.Response
{
    public class ResponseGetAllSizeDto
    {
        public int ProductVariantId { get; set; }

        public enSize? Size { get; set; }

        public bool IsFoundProduct { get; set; }
    }
}