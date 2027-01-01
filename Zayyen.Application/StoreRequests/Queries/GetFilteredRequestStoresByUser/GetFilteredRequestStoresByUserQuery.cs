using Zayyen.Application.Dto.Store.Response;

namespace Zayyen.Application.StoreRequests.Queries.GetFilteredRequestStoresByUser
{
    public class GetFilteredRequestStoresByUserQuery : IRequest<Result<List<ResponseOwnerStoreDto>>>
    {
        public enStoreStatus StoreStatus { get; set; }
    }
}
