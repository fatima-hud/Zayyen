using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Admins.Queries.GetDashboardAnalytics;
using Zayyen.Application.Admins.Queries.GetDashboardSummary;
using Zayyen.Application.Admins.Queries.GetStoreOrders;
using Zayyen.Application.Admins.Queries.GetStoreStats;
using Zayyen.Application.Dto.Admin.Response;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AdminController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseDashboardSummaryDto>> GetDashboardSummary([FromQuery] GetDashboardSummaryQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseDashboardSummaryDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseDashboardAnalyticsDto>> GetDashboardAnalytics([FromQuery] GetDashboardAnalyticsQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseDashboardAnalyticsDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseStoreStatsDto>> GetStoreStats([FromQuery] GetStoreStatsQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseStoreStatsDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ApiResult<ResponseStoreOrdersDto>> GetStoreOrders([FromQuery] GetStoreOrdersQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseStoreOrdersDto>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
