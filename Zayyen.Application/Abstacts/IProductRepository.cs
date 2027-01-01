using System.Security.Cryptography;
using Zayyen.Application.Dto.Admin.Response;
using Zayyen.Application.Dto.Product.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Enums;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IProductRepository : IGenericRepositoryAsync<Product>
    {
      
        Task<List<ResponseGetDiscountProductDto>> FilterAsync(enType? Type, string? Color, enSize? Size, decimal? minPrice, decimal? maxPrice,CancellationToken cancellationToken);
        Task<bool> IsProductHasSizeAsync(int productId, string color, enSize size);
        Task<bool> IsProductHasColorAsync(int productId, string Color);
        Task<double> GetRatingAsync(int productId,CancellationToken cancellationToken);
        Task<Store> GetStoreByProductIdAsync(int productId);
        Task<List<Product>> GetAllProductByStoreAsync(int storeId);
        Task<List<Product>> GetAllDiscountProductsByStoreAsync(int storeId,CancellationToken cancellationToken);
        Task<List<Product>> GetAllDiscountProductsAsync(CancellationToken cancellationToken);
        Task<ResponseProductDashboardDto> GetProductDashboardsAsync(int storeId, int pageNumber, int pageSize);
        Task<ResponseDashboardSummaryDto> GetDashboardSummaryAsync(int storeId);
        Task<ResponseDashboardAnalyticsDto> GetDashboardAnalyticsAsync(int storeId, DateTime FromDate, DateTime EndDate);
        Task<List<ResponseGetDiscountProductDto>> SearchAdvancedAsync(string? keyword, enType? type, string? color, enSize? size, decimal? minPrice, decimal? maxPrice,CancellationToken cancellationToken);
        Task<List<string>> GetDistinctColorsAsync(CancellationToken cancellationToken);
        Task<Product> GetProductWithStoreAsync(int productId);
    }
}
