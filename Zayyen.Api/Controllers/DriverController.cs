using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Drivers.Commands.ConvertDriverToUser;
using Zayyen.Application.Drivers.Commands.ConvertUserToDriver;
using Zayyen.Application.Drivers.Queries.GetAll;
using Zayyen.Application.Dto.Driver;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class DriverController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<List<ResponseDriverDto>>> GetAll(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllDriversQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseDriverDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<bool>> ConvertUserToDriver([FromBody] ConvertUserToDriverCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<bool>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<bool>> ConvertDriverToUser([FromBody] ConvertDriverToUserCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<bool>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
