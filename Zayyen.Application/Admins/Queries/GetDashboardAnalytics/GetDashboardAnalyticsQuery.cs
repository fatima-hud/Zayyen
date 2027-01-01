using Zayyen.Application.Dto.Admin.Response;

namespace Zayyen.Application.Admins.Queries.GetDashboardAnalytics;

public class GetDashboardAnalyticsQuery : IRequest<Result<ResponseDashboardAnalyticsDto>>
{
    public int StoreId { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? EndDate { get; set; }
}
