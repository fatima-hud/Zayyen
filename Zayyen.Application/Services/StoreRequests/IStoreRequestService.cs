using Zayyen.Application.Dto.RequestStore.Request;
using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Dto.Store.Response;
using Zayyen.Core.Enums;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.StoreRequests
 {
    public interface IStoreRequestService
     {
        public Task <Result <ResponseRequestStoreDto >> AddAsync(string userId, RequestStoreDto request,CancellationToken cancellationToken=default);
        public Task <Result <ResponseGetFilesByStoreDto >> GetFilesByStoreAsync(string userId, int storeId);
        public Task <Result <List <ResponseOwnerStoreDto >>> GetAllRequestStoreByUserAsync(string userId);
        public Task <Result <List <ResponseOwnerStoreDto >>> GetFilterRequestStoresByUserAsync(string userId, enStoreStatus storeStatus);
    }
}
