using Zayyen.Application.Dto.CartItem.Response;
using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface ICartItemRepository : IGenericRepositoryAsync<CartItem>
    {
        Task<CartItem> GetExistingItemAsync(int cartId, int productSizeId);
        Task<List<ResponseGetCartItemDto>> GetCartItemsByCartIdAsync(int cartId);
        Task<List<CartItem>> GetItemsByListIdsAsync(int cartId, List<int> itemsIds);
        Task<decimal> GetTotalPriceAsync(int cartId);
        Task<List<IGrouping<int, CartItem>>> GroupingItemsForStoresAsync(int cartId);
    }
}
