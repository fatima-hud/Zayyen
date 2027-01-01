using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Categories.Commands.Add;
using Zayyen.Application.Categories.Commands.Delete;
using Zayyen.Application.Categories.Queries.GetAll;
using Zayyen.Application.Dto.Category.Response;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseCategory>>> GetAll(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllCategoriesQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseCategory>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<ResponseCategory>> Add([FromBody] AddCategoryCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseCategory>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult> Delete([FromQuery] DeleteCategoryCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }
    }
}
