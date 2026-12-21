using Zayyen.Application.Dto.Order.Response;
using Zayyen.Core.DtoHelping.ProductInventory;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.OrderItems
 {
    public interface IOrderItemService
     {
        Task <Result <List <ResponseOrderItemDto >>> GetOrderDetails(string userId, int orderId);
        Task <Result <List <ResponseGetOrderDetailesDto >>> GetProductInventoryAsync(string userId, DateTime ?startDate, DateTime ?endDate);
    }
}
