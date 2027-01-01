using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.StoreRequests.Commands.AddStoreRequest;
using Zayyen.Application.StoreRequests.Queries.GetAllRequestStoresByUser;
using Zayyen.Application.StoreRequests.Queries.GetFilesByStore;
using Zayyen.Application.StoreRequests.Queries.GetFilteredRequestStoresByUser;
using Zayyen.Application.StoreRequests.Commands.CancelStoreRequest;
using Zayyen.Application.StoreRequests.Commands.UpdateStoreRequest;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StoreRequestController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<ApiResult<ResponseRequestStoreDto>> Add([FromForm] AddStoreRequestCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseRequestStoreDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<ApiResult<List<ResponseOwnerStoreDto>>> GetAllByUser(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllRequestStoresByUserQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseOwnerStoreDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<ApiResult<List<ResponseOwnerStoreDto>>> GetFilteredByUser([FromQuery] GetFilteredRequestStoresByUserQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseOwnerStoreDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<ApiResult<ResponseGetFilesByStoreDto>> GetFiles([FromQuery] GetFilesByStoreQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseGetFilesByStoreDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult<ResponseUpdateRequestStoreDto>> Update([FromBody] UpdateStoreRequestCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseUpdateRequestStoreDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult> Cancel([FromQuery] CancelStoreRequestCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }
    }
}
