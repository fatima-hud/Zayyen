using Zayyen.Application.Dto.Order.Response;
using Zayyen.Core.Entity;
using Zayyen.Core.Enums;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IOrderRepository : IGenericRepositoryAsync<Order>
    {
        Task<List<Order>> GetAllOrderAsync(string userId);
        Task<List<Order>> GetAllFilterOrdersAsync(enOrderStatus orderStatus, int pageNumber, int pageSize, bool? isPickup = null);
        Task<ResponseOrderTrackingDto?> GetTrackingAsync(int orderId, string userId, bool isSuperAdmin, bool isDriver);
        Task<bool> UpdateDriverLocationAsync(string driverId, int orderId, double lat, double lng);
        Task<List<ResponseGetOrderDto>> GetDriverOrdersAsync(string driverId);
        Task<Order?> GetOrderByDriverAsync(int orderId, string driverId);
        Task<bool> HasActiveOrderAsync(string userId);
        Task<bool> HasActiveDeliveryOrderAsync(string userId);
    }
}
