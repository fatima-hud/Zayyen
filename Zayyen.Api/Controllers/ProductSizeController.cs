using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.ProductSize.Response;
using Zayyen.Application.ProductSizes.Commands.Add;
using Zayyen.Application.ProductSizes.Commands.Delete;
using Zayyen.Application.ProductSizes.Commands.UpdateQuantity;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductSizeController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<List<ResponseGetProductSizeDto>>> Add([FromBody] AddProductSizesCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetProductSizeDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseGetProductSizeDto>> UpdateQuantity([FromBody] UpdateProductSizeQuantityCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseGetProductSizeDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult> Delete([FromQuery] DeleteProductSizeCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }
    }
}
