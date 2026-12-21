using Zayyen.Application.Dto.Order.Response;
namespace Zayyen.Application.Dto.Checkout.Response
 {
    public class CheckoutDto
     {
        public ResponseAddOrderDto Order { get; set; } = new ResponseAddOrderDto();
        public List<ResponseOrderItemDto> Items { get; set; } = new List<ResponseOrderItemDto>();
        
    }
}
