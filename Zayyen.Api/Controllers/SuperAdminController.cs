using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Checkouts.Commands.UpdateOrderStatus;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Dto.Role.Response;
using Zayyen.Application.Dto.SuperAdmin;
using Zayyen.Application.SuperAdmins.Commands.AddRole;
using Zayyen.Application.SuperAdmins.Commands.ApproveStoreRequest;
using Zayyen.Application.SuperAdmins.Commands.RejectStoreRequest;
using Zayyen.Application.SuperAdmins.Commands.RemoveRole;
using Zayyen.Application.SuperAdmins.Commands.RevokeToken;
using Zayyen.Application.SuperAdmins.Commands.UnbanUser;
using Zayyen.Application.SuperAdmins.Queries.GetAllPendingStoreRequests;
using Zayyen.Application.SuperAdmins.Queries.GetAllRolesByUser;
using Zayyen.Application.SuperAdmins.Queries.GetDashboardStats;
using Zayyen.Application.SuperAdmins.Queries.GetOrdersByFilter;
using Zayyen.Application.SuperAdmins.Queries.GetStoreRequestsByFilter;
using Zayyen.Application.Users.Commands.DeleteAccount;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class SuperAdminController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<DashboardStatsDto>> GetDashboardStats([FromQuery] GetDashboardStatsQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<DashboardStatsDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<List<ResponsePendingStoreDto>>> GetPendingStoreRequests(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetAllPendingStoreRequestsQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponsePendingStoreDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<List<ResponsePendingStoreDto>>> GetStoreRequestsByFilter([FromQuery] GetStoreRequestsByFilterQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponsePendingStoreDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<List<ResponseAddOrderDto>>> GetOrdersByFilter([FromQuery] GetOrdersByFilterQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseAddOrderDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<List<ResponseGetRolesByUserDto>>> GetRolesByUser([FromQuery] GetAllRolesByUserQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetRolesByUserDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<ResponseApprovedStoreRequestDto>> ApproveStoreRequest([FromBody] ApproveStoreRequestCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseApprovedStoreRequestDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<ResponseRejectedStoreRequestDto>> RejectStoreRequest([FromBody] RejectStoreRequestCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseRejectedStoreRequestDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult> AddRole([FromBody] AddRoleCommand dto, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(dto, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult> RemoveRole([FromBody] RemoveRoleCommand dto, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(dto, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<bool>> RevokeToken([FromBody] RevokeTokenCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<bool>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<bool>> UnbanUser([FromBody] UnbanUserCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<bool>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult> DeleteAccount([FromQuery] DeleteAccountCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }

      

    }
}
