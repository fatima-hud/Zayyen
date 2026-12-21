using Zayyen.Application.Dto.Driver;
using Zayyen.Application.Dto.Order.Request;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Core.Enums;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.Orders
 {
    public interface IOrderService
     {
        Task <Result <List <ResponseGetOrderDto >>> GetAllOrdersAsync(string userId);
        Task <Result <ResponseOrderTrackingDto >> GetTrackingAsync(string userId, bool isSuperAdmin, bool isDriver, int orderId);
        Task <Result <bool >> DriverSetStatusAsync(string driverId, int orderId, enOrderStatus newStatus);
        Task <Result <bool >> AssignDriverAsync(int orderId, string driverId);
        Task <Result <bool >> UpdateDriverLocationAsync(string driverId, RequestUpdateDriverLocationDto request);
        Task <Result <List <ResponseGetOrderDto >>> GetDriverOrdersAsync(string driverId);
        Task <Result <ResponseResolveItemsDto >> ResolveItemsAsync(string driverId, RequestResolveItemsDto request);
    }
}
