using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.DeliverySettings.Commands.Update;
using Zayyen.Application.DeliverySettings.Queries.Get;
using Zayyen.Application.Dto.DeliverySettingsDto;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DeliverySettingsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<DeliverySettingsDto>> Get(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetDeliverySettingsQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<DeliverySettingsDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<DeliverySettingsDto>> Update([FromBody] UpdateDeliverySettingsCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<DeliverySettingsDto>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
