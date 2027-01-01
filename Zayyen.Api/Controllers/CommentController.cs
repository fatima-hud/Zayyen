using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Comments.Commands.Add;
using Zayyen.Application.Comments.Commands.Delete;
using Zayyen.Application.Comments.Commands.Update;
using Zayyen.Application.Comments.Queries.GetAllByProduct;
using Zayyen.Application.Dto.Comment.Response;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CommentController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<List<ResponseGetCommentDto>>> GetAllByProduct([FromQuery] GetAllCommentsQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetCommentDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize]
        public async Task<ApiResult<ResponseAddCommentDto>> Add([FromBody] AddCommentCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseAddCommentDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult<ResponseAddCommentDto>> Update([FromBody] UpdateCommentCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseAddCommentDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize]
        public async Task<ApiResult> Delete([FromQuery] DeleteCommentCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }
    }
}
