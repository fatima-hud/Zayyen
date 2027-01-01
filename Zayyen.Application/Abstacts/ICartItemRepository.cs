using Zayyen.Application.Dto.CartItem.Response;
using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface ICartItemRepository : IGenericRepositoryAsync<CartItem>
    {
        Task<CartItem> GetExistingItemAsync(int cartId, int productSizeId,CancellationToken cancellationToken);
        Task<List<ResponseGetCartItemDto>> GetCartItemsByCartIdAsync(int cartId,CancellationToken cancellationToken);
        Task<List<CartItem>> GetItemsByListIdsAsync(int cartId, List<int> itemsIds,CancellationToken cancellationToken);
        Task<decimal> GetTotalPriceAsync(int cartId,CancellationToken cancellationToken);
        Task<List<IGrouping<int, CartItem>>> GroupingItemsForStoresAsync(int cartId,CancellationToken cancellationToken );
    }
}
