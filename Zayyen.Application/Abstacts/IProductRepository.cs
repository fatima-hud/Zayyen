using System.Security.Cryptography;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.DtoHelping.Admin.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Enums;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IProductRepository : IGenericRepositoryAsync<Product>
    {
        Task<List<Product>> SearchAsync(string Query);
        Task<List<ResponseGetDiscountProductDto>> FilterAsync(enType? Type, string? Color, enSize? Size, decimal? minPrice, decimal? maxPrice);
        Task<bool> IsProductHasSizeAsync(int productId, string color, enSize size);
        Task<bool> IsProductHasColorAsync(int productId, string Color);
        Task<double> GetRatingAsync(int productId);
        Task<Store> GetStoreByProductIdAsync(int productId);
        Task<List<Product>> GetAllProductByStoreAsync(int storeId);
        Task<List<Product>> GetAllDiscountProductsByStoreAsync(int storeId);
        Task<List<Product>> GetAllDiscountProductsByAllStoresAsync();
        Task<ResponseProductDashboardDto> GetProductDashboardsAsync(int storeId, int pageNumber, int pageSize);
        Task<ResponseDashboardSummaryDto> GetDashboardSummaryAsync(int storeId);
        Task<ResponseDashboardAnalyticsDto> GetDashboardAnalyticsAsync(int storeId, DateTime FromDate, DateTime EndDate);
        Task<List<ResponseGetDiscountProductDto>> SearchAdvancedAsync(string? keyword, enType? type, string? color, enSize? size, decimal? minPrice, decimal? maxPrice);
        Task<List<string>> GetDistinctColorsAsync();
        Task<Product> GetProductWithStoreAsync(int productId);
    }
}
