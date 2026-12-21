using Zayyen.Application.Dto.Checkout.Request;
using Zayyen.Application.Dto.Checkout.Response;
using Zayyen.Application.Dto.DeliverySettings;
using Zayyen.Application.Dto.Order.Request;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.CheckoutsV2
 {
    public interface ICheckoutServiceV2
     {
        Task <Result <CheckoutDto >> CheckoutAsync(string userId, RequestAddOrderDto request,CancellationToken cancellationToken = default);
        Task <Result <ResponseCancelOrderDto >> CancelOrderAsync(string userId, int orderId);
        Task <Result <ResponseAddOrderDto >> UpdateOrderStatusAsync(int orderId, RequestUpdateOrderStatusDto request);
        Task <Result <DeliveryFeeResponseDto >> EstimateDeliveryFeeAsync(string userId, RequestEstimateDeliveryFeeDto request);
    }
}
