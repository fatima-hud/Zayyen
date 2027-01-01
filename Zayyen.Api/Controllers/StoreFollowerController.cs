using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Dto.StoreFollower.Response;
using Zayyen.Application.StoreFollowers.Commands.ToggleFollow;
using Zayyen.Application.StoreFollowers.Queries.GetFollowedProducts;
using Zayyen.Application.StoreFollowers.Queries.GetFollowedStores;
using Zayyen.Application.StoreFollowers.Queries.GetFollowersCount;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StoreFollowerController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<ApiResult<ResponseGetStoreFollowerDto>> ToggleFollow([FromBody] ToggleStoreFollowCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseGetStoreFollowerDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<ApiResult<List<ResponseStoreDto>>> GetFollowedStores(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetFollowedStoresQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseStoreDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<ApiResult<List<ResponseGetProductsFollowerDto>>> GetFollowedProducts(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetFollowedStoresProductsQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetProductsFollowerDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<int>> GetFollowersCount([FromQuery] GetStoreFollowersCountQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<int>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
