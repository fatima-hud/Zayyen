using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.ProductImages.Commands.Add;
using Zayyen.Application.ProductImages.Commands.Delete;
using Zayyen.Application.ProductImages.Commands.SetMain;
using Zayyen.Application.ProductImages.Queries.GetByProduct;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductImageController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseProductImageDto>>> GetByProduct([FromQuery] GetProductImagesQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseProductImageDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseProductImageDto>> Add([FromForm] AddProductImageCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseProductImageDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult> SetMain([FromQuery] SetMainProductImageCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult> Delete([FromQuery] DeleteProductImageCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }
    }
}
