using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IStoreFollowerRepository : IGenericRepositoryAsync<StoreFollower>
    {
        Task<StoreFollower?> GetStoreFollowerByUserAsync(string userId, int storeId);
        Task<List<Product>> GetProductsofStoreFollowerByUserIdAsync(string userId);
        Task<int> GetStoreFollowersCountAsync(int storeId);
        Task<List<Store>> GetStoreFollowByUserAsync(string userId);
    }
}
