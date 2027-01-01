using Zayyen.Application.Dto.Checkout.Response;

namespace Zayyen.Application.Checkouts.Commands.CancelOrder
{
   public class CancelOrderCommand : IRequest<Result<ResponseCancelOrderDto>>
    {
      
        public int OrderId { get; set; }

    }
}
