namespace Zayyen.Application.Dto.CartItem.Response
{
    public class ResponseGetInfoCartDto
    {
        public List<ResponseGetCartItemDto> CartItemDto { get; set; } = new List<ResponseGetCartItemDto>();
        public decimal TotalPrice { get; set; }
       
    }
}
