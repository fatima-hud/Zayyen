using Zayyen.Application.Dto.Admin.Response;

namespace Zayyen.Application.Admins.Queries.GetStoreStats;

public class GetStoreStatsQuery : IRequest<Result<ResponseStoreStatsDto>>
{
    public int StoreId { get; set; }
}
