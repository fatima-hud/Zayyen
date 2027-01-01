using Zayyen.Application.Dto.Store.Response;

namespace Zayyen.Application.StoreFollowers.Queries.GetFollowedStores;

public class GetFollowedStoresQuery : IRequest<Result<List<ResponseStoreDto>>>
{
}
