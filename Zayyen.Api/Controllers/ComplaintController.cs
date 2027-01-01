using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Complaints.Commands.Add;
using Zayyen.Application.Complaints.Queries.GetByStore;
using Zayyen.Application.Complaints.Queries.GetByUser;
using Zayyen.Application.Dto.Complaint.Response;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ComplaintController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        [Authorize]
        public async Task<ApiResult<ResponseAddComplaintDto>> Add([FromBody] AddComplaintCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseAddComplaintDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<List<ResponseGetComplaintByStoreDto>>> GetByStore(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetStoreComplaintsQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetComplaintByStoreDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize]
        public async Task<ApiResult<List<ResponseGetComplaintByUserDto>>> GetByUser(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetUserComplaintsQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetComplaintByUserDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
