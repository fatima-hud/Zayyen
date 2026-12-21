using Zayyen.Application.Dto;
using Zayyen.Application.Dto.Order.Response;
using Zayyen.Application.Dto.RequestStore.Request;
using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Core.DtoHelping.SuperAdmin;
using Zayyen.Core.Enums;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.SuperAdmins
 {
    public interface ISuperAdminService
     {
        Task <Result <bool >> RevokeTokenAsync(string userId);
        Task <Result > AddRoleAsync(string SadminId, AddRoleDto dto);
        Task <Result > RemoveRoleAsync(string SadminId, AddRoleDto dto);
        public Task <Result <ResponseApprovedStoreRequestDto >> ApprovedStoreRequestAsync(int requestId,CancellationToken cancellationToken=default);
        public Task <Result <ResponseRejectedStoreRequestDto >> RejectedStoreRequestAsync(RequestRejectdDto dto,CancellationToken cancellationToken=default);
        public Task <Result <List <ResponsePendingStoreDto >>> GetAllPendingRequestStore();
        public Task <Result <List <ResponsePendingStoreDto >>> GetAllRequestStoreByFilter(enStoreStatus storeStatus, int pageNumber, int pageSize);
        public Task <Result <List <ResponseAddOrderDto >>> GetAllFilterOrders(enOrderStatus orderStatus, int pageNumber, int pageSize, bool ?isPickup = null);
        public Task <Result <bool >> UnbanUserAsync(string userId);
        //publicTask<Result<List<ResponseGetRolesByUserDto>>>GetAllRolesByUserAsync(stringuserId);
        public Task <Result <DashboardStatsDto >> GetDashboardStatsAsync(string range = "30d");
    }
}
