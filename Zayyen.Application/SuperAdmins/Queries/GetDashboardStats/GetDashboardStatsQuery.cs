using Zayyen.Application.Dto.SuperAdmin;

namespace Zayyen.Application.SuperAdmins.Queries.GetDashboardStats
{
    public class GetDashboardStatsQuery : IRequest<Result<DashboardStatsDto>>
    {
        public string Range { get; set; } = "30d";
    }
}
