using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Orders.Commands.AssignDriver;
using Zayyen.Application.Orders.Commands.DriverSetStatus;
using Zayyen.Application.Orders.Commands.ResolveItems;
using Zayyen.Application.Orders.Commands.UpdateDriverLocation;
using Zayyen.Application.Orders.Queries.GetAll;
using Zayyen.Application.Orders.Queries.GetDriverOrders;
using Zayyen.Application.Orders.Queries.GetTracking;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OrderController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<ApiResult<List<ResponseGetOrderDto>>> GetAll(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllOrdersQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetOrderDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<ApiResult<ResponseOrderTrackingDto>> GetTracking([FromQuery] GetOrderTrackingQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseOrderTrackingDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Driver")]
        public async Task<ApiResult<List<ResponseGetOrderDto>>> GetDriverOrders(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetDriverOrdersQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetOrderDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<bool>> AssignDriver([FromBody] AssignDriverCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<bool>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "Driver")]
        public async Task<ApiResult<bool>> DriverSetStatus([FromBody] DriverSetStatusCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<bool>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "Driver")]
        public async Task<ApiResult<bool>> UpdateDriverLocation([FromBody] UpdateDriverLocationCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<bool>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult<ResponseResolveItemsDto>> ResolveItems([FromBody] ResolveItemsCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseResolveItemsDto>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
