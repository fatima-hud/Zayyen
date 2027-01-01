
namespace Zayyen.Application.StoreFollowers.Queries.GetFollowersCount;

public class GetStoreFollowersCountQuery : IRequest<Result<int>>
{
    public int StoreId { get; set; }
}
