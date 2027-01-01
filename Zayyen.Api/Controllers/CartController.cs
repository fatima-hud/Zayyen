using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Carts.Commands.AddItem;
using Zayyen.Application.Carts.Commands.DeleteItems;
using Zayyen.Application.Carts.Commands.UpdateItem;
using Zayyen.Application.Carts.Queries.GetCart;
using Zayyen.Application.Dto.CartItem.Response;
using Zayyen.Application.Dto.Response;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CartController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<ApiResult<ResponseGetInfoCartDto>> GetCart(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetCartQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseGetInfoCartDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize]
        public async Task<ApiResult<ResponseCartItemDto>> AddItem([FromBody] AddCartItemCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseCartItemDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult<ResponseUpdateQuantityItemInCartDto>> UpdateItem([FromBody] UpdateCartItemCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseUpdateQuantityItemInCartDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize]
        public async Task<ApiResult> DeleteItems([FromBody] DeleteCartItemsCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }
    }
}
