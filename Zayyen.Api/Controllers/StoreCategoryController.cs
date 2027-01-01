using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.StoreCategory.Response;
using Zayyen.Application.StoreCategories.Commands.Add;
using Zayyen.Application.StoreCategories.Commands.Delete;
using Zayyen.Application.StoreCategories.Queries.GetByStore;
using Zayyen.Application.StoreCategories.Queries.GetMine;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StoreCategoryController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseGetStoreCategoryDto>>> GetByStore([FromQuery] GetStoreCategoriesByStoreQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetStoreCategoryDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<List<ResponseGetStoreCategoryDto>>> GetMine([FromQuery] GetMyStoreCategoriesQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetStoreCategoryDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseGetStoreCategoryDto>> Add([FromBody] AddStoreCategoryCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseGetStoreCategoryDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult> Delete([FromQuery] DeleteStoreCategoryCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }
    }
}
