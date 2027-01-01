using Zayyen.Application.Dto.Product.Response;
namespace Zayyen.Application.Products.Queries.GetAllDiscountProductByStore;

    public class GetAllDiscountProductByStoreQuery: IRequest<Result<List<ResponseGetDiscountProductByStoreDto>>> 
{
    public int StoreId { get; set; }

}