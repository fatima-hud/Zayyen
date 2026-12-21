using Zayyen.Application.Dto.Product.Response;
using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Dto.StoreFollower.Request;
using Zayyen.Application.Dto.StoreFollower.Response;
using Zayyen.Core.Results;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Application.Services.StoreFollowers
 {
    public interface IStoreFollowerService
     {
        Task <Result <ResponseGetStoreFollowerDto >> UpdateFollowAsync(string userId, RequestFollowStoreDto request, CancellationToken cancellationToken = default);
        Task <Result <List <ResponseGetProductsFollowerDto >>> GetProductsOfFollowerStoresByUserAsync(string userId);
        Task <Result <int >> GetStoreFollowersCountAsync(int storeId);
        Task <Result <List <ResponseStoreDto >>> GetStoreFollowByUserAsync(string userId);
    }
}
