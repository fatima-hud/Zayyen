namespace Zayyen.Infrastructure.Repositories
{
    public class CategoryRepository : GenericRepositoryAsync<Category>, ICategoryRepository
    {
        public CategoryRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<bool> IsCategoryFound(string Name)
        {
            var res = await _dbContext.Categories.FirstOrDefaultAsync(e => e.Name == Name);
            return res != null;
        }
    }
}
