using Zayyen.Application.Dto.Order.Response;
namespace Zayyen.Application.Dto.Checkout.Response
{
    public class ResponseCancelOrderDto
    {
        public ResponseAddOrderDto Order { get; set; } = new ResponseAddOrderDto();

    }
}
