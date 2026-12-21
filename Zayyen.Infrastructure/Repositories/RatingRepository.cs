namespace Zayyen.Infrastructure.Repositories
{
    public class RatingRepository : GenericRepositoryAsync<Rating>, IRatingRepository
    {
        public RatingRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<Rating> GetUserRatingForProductAsync(string userId, int productId)
        {
            var res = await _dbContext.Ratings.FirstOrDefaultAsync(r => r.UserId == userId && r.ProductId == productId);
            return res;
        }
    }
}
