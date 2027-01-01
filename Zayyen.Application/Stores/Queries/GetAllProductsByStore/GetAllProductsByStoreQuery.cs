using Zayyen.Application.Dto.Product.Response;

namespace Zayyen.Application.Stores.Queries.GetAllProductsByStore
{
    public class GetAllProductsByStoreQuery : IRequest<Result<List<ResponseGetProductDto>>>
    {
        public int StoreId { get; set; }
    }
}
