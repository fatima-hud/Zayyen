using Zayyen.Application.Dto.RequestStore.Response;

namespace Zayyen.Application.SuperAdmins.Queries.GetStoreRequestsByFilter
{
    public class GetStoreRequestsByFilterQuery : IRequest<Result<List<ResponsePendingStoreDto>>>
    {
        public enStoreStatus StoreStatus { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
