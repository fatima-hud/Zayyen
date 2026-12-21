using Zayyen.Core.DtoHelping.ClothingItem.Response;
namespace Zayyen.Application.Dto.ClothingItem.Response
{
    public class ResponseGetClothingItemDto
    {
        public int Id { get; set; }

        public string Color { get; set; } = string.Empty;

        public string Image { get; set; } = string.Empty;

        public string ColorHexCode { get; set; } = string.Empty;

        public List<ResponseGetAllSizeDto> ProductSizes { get; set; } = new List<ResponseGetAllSizeDto>();
    }
        
    }

