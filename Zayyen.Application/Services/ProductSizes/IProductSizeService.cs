using Zayyen.Application.Dto.ProductSize.Request;
using Zayyen.Application.Dto.ProductSize.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.ProductSizes
 {
    public interface IProductSizeService
     {
        Task <Result <List <ResponseGetProductSizeDto >>> AddAsync(string userId, int ProductColorId, List <RequestProductSizeDto > request,CancellationToken cancellationToken=default);
        Task <Result <ResponseGetProductSizeDto >> UpdateQuantityAsync(string userId, int productSize, RequestUpdateProductSizeDto request);
        Task <Result > DeleteProductSizeAsync(string userId, int productSizeId);
    }
}
