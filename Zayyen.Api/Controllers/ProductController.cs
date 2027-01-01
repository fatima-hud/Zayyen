using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.Admin.Response;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Products.Commands.Add;
using Zayyen.Application.Products.Commands.Update;
using Zayyen.Application.Products.Queries.Filter;
using Zayyen.Application.Products.Queries.GetAllDiscountProductByStore;
using Zayyen.Application.Products.Queries.GetProductDashboard;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<ResponseProductDetailsDto>> GetById([FromQuery] GetProductQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseProductDetailsDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseGetDiscountProductDto>>> Filter([FromQuery] FilterProductsQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetDiscountProductDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseGetDiscountProductDto>>> Search([FromQuery] SearchAdvancedQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetDiscountProductDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<FilterOptionsDto>> GetFilterOptions(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetFilterOptionsQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<FilterOptionsDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseGetDiscountProductDto>>> GetAllDiscounts(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllDiscountProductsQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetDiscountProductDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseGetDiscountProductByStoreDto>>> GetDiscountsByStore([FromQuery] GetAllDiscountProductByStoreQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetDiscountProductByStoreDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseProductDashboardDto>> GetDashboard([FromQuery] GetProductDashboardQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseProductDashboardDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseProductDetailsDto>> Add([FromForm] AddProductCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseProductDetailsDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseUpdateProductDto>> Update([FromForm] UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseUpdateProductDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult> Delete([FromQuery] DeleteProductCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }
    }
}
