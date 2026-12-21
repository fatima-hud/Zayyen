using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Dto.Store.Request;
using Zayyen.Application.Dto.Store.Response;
using Zayyen.Core.Results;
namespace Zayyen.Application.Services.Stores
 {
    public interface IStoreService
     {
        Task <Result > SoftDeleteAsync(string adminId, int storeId,CancellationToken cancellationToken=default);
        Task <Result <ResponseOwnerStoreDto >> GetStoreByAdminAsync(string ownerId);
        Task <Result <List <ResponseStoreDto >>> GetAllStoresAsync();
        Task <Result <ResponseStoreDto >> UpdateAsync(string userId, RequestUpdateStoreInfoDto request,CancellationToken cancellationToken=default);
        Task <Result <List <ResponseGetProductDto >>> GetAllProductsByStore(int storeId);
        //Task<Result<List<ResponseStoreDto>>>GetNearestStores(stringuserId,decimalLatitude,decimalLongitude);
        Task<Result<ResponseGetStoreImagesDto>> UpdateStoreImagesAsync(string userId, RequestUpdateStoreImagesDto request);
        Task <Result <ResponseStoreLocationDto >> UpdateLocationAsync(string userId, RequestUpdateStoreLocationDto request, CancellationToken cancellationToken = default);
    }
}
