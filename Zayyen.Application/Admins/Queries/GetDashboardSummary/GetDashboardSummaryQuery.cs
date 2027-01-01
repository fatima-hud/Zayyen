using Zayyen.Application.Dto.Admin.Response;

namespace Zayyen.Application.Admins.Queries.GetDashboardSummary;

public class GetDashboardSummaryQuery : IRequest<Result<ResponseDashboardSummaryDto>>
{
    public int StoreId { get; set; }
}
