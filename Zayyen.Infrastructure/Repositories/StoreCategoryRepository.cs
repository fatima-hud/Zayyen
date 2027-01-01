namespace Zayyen.Infrastructure.Repositories
{
    public class StoreCategoryRepository : GenericRepositoryAsync<StoreCategory>, IStoreCategoryRepository
    {
        public StoreCategoryRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<bool> IsCategoryExistByStoreAsync(int storeId, int categoryId,CancellationToken cancellationToken)
        {
            var res = await _dbContext.StoreCategories.AnyAsync(c => c.CategoryId == categoryId && c.StoreId == storeId,cancellationToken);
            return res;
        }
        public async Task<List<StoreCategory>> GetAllStoreCategoryAsync(int storeId,CancellationToken cancellationToken)
        {
            var res = await _dbContext.StoreCategories.AsNoTracking().Where(e => e.StoreId == storeId).ToListAsync(cancellationToken);
            return res;
        }
    }
}
