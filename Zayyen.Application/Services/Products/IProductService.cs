using Zayyen.Application.Dto.Product.Request;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.DtoHelping.Admin.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.Products
 {
    public interface IProductService
     {
        Task <Result <List <ResponseGetDiscountProductDto >>> SearchAsync(string Query);
        Task <Result <List <ResponseGetDiscountProductDto >>> FilterAsync(FilterDto dto);
        Task <Result <ResponseProductDetailsDto >> AddAsync(string userId, RequestAddProductDto request, CancellationToken cancellationToken = default);
        Task <Result <ResponseUpdateProductDto >> UpdateAsync(string userId, RequestUpdateProductDto request, int productId, CancellationToken cancellationToken = default);
        Task <Result > DeleteAsync(string userId, int id, CancellationToken cancellationToken = default);
        Task <Result <ResponseProductDetailsDto >> GetProductAsync(int productId);
        Task <Result <List <ResponseGetDiscountProductByStoreDto >>> GetAllDiscountProductByStore(string userId);
        Task <Result <List <ResponseGetDiscountProductDto >>> GetAllDiscountProductByAllStores();
        Task <Result <ResponseProductDashboardDto >> GetProductDashboardsAsync(string userId, int PageNumber, int PageSize);
        Task <Result <List <ResponseGetDiscountProductDto >>> SearchAdvancedAsync(SearchProductsDto dto);
        Task <Result <FilterOptionsDto >> GetFilterOptionsAsync();
    }
}
