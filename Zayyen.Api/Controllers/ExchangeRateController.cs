using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.ExchangeRate;
using Zayyen.Application.ExchangeRates.Commands.Update;
using Zayyen.Application.ExchangeRates.Queries.GetLatest;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ExchangeRateController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [AllowAnonymous]
        public async Task<ApiResult<ResponseRateDto>> GetLatest(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetLatestRateQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseRateDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<ResponseRateDto>> Update([FromBody] UpdateRateCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseRateDto>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
