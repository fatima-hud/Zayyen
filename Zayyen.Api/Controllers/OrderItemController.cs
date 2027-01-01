using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Dto.ProductInventory;
using Zayyen.Application.OrderItems.Queries.GetOrderDetails;
using Zayyen.Application.OrderItems.Queries.GetProductInventory;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class OrderItemController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<ApiResult<List<ResponseOrderItemDto>>> GetOrderDetails([FromQuery] GetOrderDetailsQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseOrderItemDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<List<ResponseGetOrderDetailesDto>>> GetProductInventory([FromQuery] GetProductInventoryQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetOrderDetailesDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
