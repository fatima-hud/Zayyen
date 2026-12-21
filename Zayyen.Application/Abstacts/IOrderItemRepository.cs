using Zayyen.Core.DtoHelping.Admin;
using Zayyen.Core.DtoHelping.ProductInventory;
using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IOrderItemRepository : IGenericRepositoryAsync<OrderItem>
    {
        Task<List<OrderItem>> GetOrderItemsAsync(int orderId);
        Task<List<IGrouping<int, OrderItem>>> GroupingItemsForStoresAsync(int orderId);
        Task<List<ResponseGetOrderDetailesDto>> GetProductInventoryAsync(int storeId, DateTime startDate, DateTime endDate);
        Task<List<StoreOrderRow>> GetStoreOrderRowsAsync(int storeId, DateTime? from, DateTime? to);
    }
}
