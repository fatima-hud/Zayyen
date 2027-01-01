using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IStoreCategoryRepository : IGenericRepositoryAsync<StoreCategory>
    {
        Task<bool> IsCategoryExistByStoreAsync(int storeId, int categoryId,CancellationToken cancellationToken);
        Task<List<StoreCategory>> GetAllStoreCategoryAsync(int storeId,CancellationToken cancellationToken);
    }
}
