using Microsoft.AspNetCore.Http;
namespace Zayyen.Application.Dto.ClothingItem.Request
{
    public class RequestUpdateClothingItemDto
    {
        public string? Color { get; set; }
     
        public IFormFile? Image { get; set; }
       
    }
}
