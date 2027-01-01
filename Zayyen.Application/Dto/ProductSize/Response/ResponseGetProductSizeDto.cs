namespace Zayyen.Application.Dto.ProductSize.Response
{
    public class ResponseGetProductSizeDto
    {
        public enSize? Size { get; set; }

        public int Quantity { get; set; }

        public bool IsFound { get; set; }
    }
}