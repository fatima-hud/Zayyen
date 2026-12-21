
using Zayyen.Core.DtoHelping.Admin;
using Zayyen.Core.DtoHelping.Admin.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.Admin
{
    public interface IAdminService
    {
        Task<Result<ResponseDashboardSummaryDto>> GetDashboardSummaryAsync(string adminId);
        Task<Result<ResponseDashboardAnalyticsDto>> GetDashboardAnalyticsAsync(string adminId, DateTime? fromDate, DateTime? endDate);
        Task<Result<ResponseStoreStatsDto>> GetStoreStatsAsync(string adminId);
        Task<Result<ResponseStoreOrdersDto>> GetStoreOrdersAsync(string adminId, DateTime? from, DateTime? to);
    }
}
