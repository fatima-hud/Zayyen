using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Stores.Commands.SoftDeleteStore;
using Zayyen.Application.Stores.Commands.UpdateStore;
using Zayyen.Application.Stores.Commands.UpdateStoreImages;
using Zayyen.Application.Stores.Commands.UpdateStoreLocation;
using Zayyen.Application.Stores.Queries.GetAllProductsByStore;
using Zayyen.Application.Stores.Queries.GetAllStores;
using Zayyen.Application.Stores.Queries.GetAllStoresByAdminQuery;
using Zayyen.Application.Stores.Queries.GetStoreByAdmin;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StoreController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseStoreDto>>> GetAll(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllStoresQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseStoreDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseGetProductDto>>> GetProducts([FromQuery] GetAllProductsByStoreQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetProductDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseOwnerStoreDto>> GetByAdmin([FromQuery] GetStoreByAdminQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseOwnerStoreDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseStoreDto>> Update([FromBody] UpdateStoreCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseStoreDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseGetStoreImagesDto>> UpdateImages([FromForm] UpdateStoreImagesCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseGetStoreImagesDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseStoreLocationDto>> UpdateLocation([FromBody] UpdateStoreLocationCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseStoreLocationDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult> Delete([FromQuery] SoftDeleteStoreCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<int>> GetMyStoreId([FromServices] IStoreRepository stores, CancellationToken cancellationToken)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            var owned = await stores.GetAllStoresByAdminAsync(userId, cancellationToken);
            return ApiResult<int>.Ok(owned.Select(s => s.Id).OrderBy(id => id).FirstOrDefault());
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<List<ResponseStoreDto>>> GetAllStoresByAdmin( CancellationToken cancellationToken)
        {
            var res=await mediator.Send(new GetAllStoresByAdminQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseStoreDto>>.Ok(res.Value) : this.ToApiResult(res);

        }
       

    }
}
