using System.ComponentModel.DataAnnotations;

namespace Zayyen.Application.Dto.ClothingItem.Request
{
    public class RequestCompleteOutfitDto
    {
        [Required]
        public int ProductId { get; set; }

        public int? ColorId { get; set; }
    }
}