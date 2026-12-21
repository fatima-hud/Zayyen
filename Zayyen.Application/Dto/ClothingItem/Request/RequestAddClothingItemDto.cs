using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
namespace Zayyen.Application.Dto.ClothingItem.Request
{
    public class RequestAddClothingItemDto
    {
        [Required]
        public string Color { get; set; } = string.Empty;

        [Required]
        public string ColorHexCode { get; set; } = string.Empty;

        [Required]
        public IFormFile Image { get; set; } =null!;

    }
}
