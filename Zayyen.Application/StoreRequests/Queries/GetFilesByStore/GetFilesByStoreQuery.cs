using Zayyen.Application.Dto.RequestStore.Response;

namespace Zayyen.Application.StoreRequests.Queries.GetFilesByStore
{
    public class GetFilesByStoreQuery : IRequest<Result<ResponseGetFilesByStoreDto>>
    {
        public int StoreId { get; set; }
    }
}
