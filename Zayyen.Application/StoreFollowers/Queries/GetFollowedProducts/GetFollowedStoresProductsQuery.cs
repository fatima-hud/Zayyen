using Zayyen.Application.Dto.Product.Response;

namespace Zayyen.Application.StoreFollowers.Queries.GetFollowedProducts;

public class GetFollowedStoresProductsQuery : IRequest<Result<List<ResponseGetProductsFollowerDto>>>
{
}
