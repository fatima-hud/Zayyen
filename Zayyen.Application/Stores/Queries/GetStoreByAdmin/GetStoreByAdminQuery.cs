using Zayyen.Application.Dto.Store.Response;

namespace Zayyen.Application.Stores.Queries.GetStoreByAdmin
{
    public class GetStoreByAdminQuery : IRequest<Result<ResponseOwnerStoreDto>>
    {
      public int StoreId { get; set; }
    }
}
