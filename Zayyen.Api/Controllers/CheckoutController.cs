using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Checkouts.Commands.CancelOrder;
using Zayyen.Application.Checkouts.Commands.Checkout;
using Zayyen.Application.Checkouts.Commands.UpdateOrderStatus;
using Zayyen.Application.Checkouts.Queries.EstimateDeliveryFeeQuery;
using Zayyen.Application.Dto.Checkout.Response;
using Zayyen.Application.Dto.DeliverySettings;
using Zayyen.Application.Dto.Order.Response;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CheckoutController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<ApiResult<CheckoutDto>> Checkout([FromBody] CheckoutCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<CheckoutDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize]
        public async Task<ApiResult<DeliveryFeeResponseDto>> EstimateDeliveryFee([FromBody] EstimateDeliveryFeeQuery dto, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(dto, cancellationToken);
            return res.IsSuccess ? ApiResult<DeliveryFeeResponseDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult<ResponseCancelOrderDto>> CancelOrder([FromBody] CancelOrderCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseCancelOrderDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<ResponseAddOrderDto>> UpdateOrderStatus([FromBody] UpdateOrderStatusCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseAddOrderDto>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
