using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.Rating.Response;
using Zayyen.Application.Ratings.Commands.Add;
using Zayyen.Application.Ratings.Queries.GetByUser;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class RatingController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<ApiResult<ResponseRatingDto>> Add([FromBody] AddRatingCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseRatingDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<ApiResult<int>> GetByUser([FromQuery] GetProductRatingByUserQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<int>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
