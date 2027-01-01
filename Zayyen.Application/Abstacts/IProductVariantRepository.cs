using Zayyen.Application.Dto.ClothingItem.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Enums;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IProductVariantRepository : IGenericRepositoryAsync<ProductVariant>
    {
        Task<ProductVariant?> GetProductSizeAsync(int productVariantId);
        Task<ProductVariant?> GetProductSizeByProductColorAndSizeAsync(int productId, string colorHex, enSize? size);
        Task<List<ResponseSuggestProductDto>> GetAllSuggestClothingItemsByProductId(
        int productId, string? colorHex, int perSlot = 4);
        Task<List<ResponseGetAllColorDto>> GetAllColorByProduct(int productId,CancellationToken cancellationToken);
        Task<List<ResponseGetAllSizeDto>> GetAllSizeByProduct(int productId,CancellationToken cancellationToken);
        Task<bool> IsProductColorHasSizeAsync(int productId, enSize size, string Color);
        Task<List<ProductVariant>> GetAllClothingItemByProductAsync(int productId);
        Task<List<ResponseGetAllSizeDto>> GetAllSizeByProductColor(int productId, string colorHex);
        Task<int> GetProductByProductColorAsync(int productVariantId);
        Task<List<ProductVariant>> GetProductInventoryAlertAsync(int storeId);
        Task<string?> GetClothingItemImageAsync(int productId, string color);
        Task<List<ProductImage>> GetImagesByProductAsync(int productId);
        Task<ProductVariant?> GetProductColorIdAsync(int productId, string color);
        Task<bool> IsProductHasColorAsync(int productId, string color);
        Task<ProductVariant?> GetProductColorWithProductAsync(int productVariantId);
        Task<List<ProductVariant>> GetByColorAsync(int productId, string color);
        Task<List<ProductVariant>> GetByProductAsync(int productId);
        Task<bool> ExistsAsync(int productId, string color, enSize? size);
    }
}
