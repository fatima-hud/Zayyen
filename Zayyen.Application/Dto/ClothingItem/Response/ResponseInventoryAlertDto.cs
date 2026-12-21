using Zayyen.Core.Enums;
namespace Zayyen.Application.Dto.ClothingItem.Response
{
    public class ResponseInventoryAlertDto
    {
        public int Id { get; set; }
        
        public int ProductId { get; set; }

        public string Color { get; set; } = string.Empty;
       
        public enSize? Size { get; set; }

        public int Quantity { get; set; }

        public string ColorHexCode { get; set; } = string.Empty;

    }
}
