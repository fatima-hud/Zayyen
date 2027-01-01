using Zayyen.Application.Dto.Checkout.Response;

namespace Zayyen.Application.Checkouts.Commands.Checkout
{
    public class CheckoutCommand : IRequest<Result<CheckoutDto>>
    {
        public string Address { get; set; } = string.Empty;
        public bool IsPickup { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
    }
}