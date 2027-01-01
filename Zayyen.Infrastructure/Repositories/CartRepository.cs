
namespace Zayyen.Infrastructure.Repositories
{
    public class CartRepository : GenericRepositoryAsync<Cart>, ICartRepository
    {
        public CartRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<Cart> GetCartByUserIdAsync(string userId,CancellationToken cancellationToken)
        {
            var res = await _dbContext.Carts.FirstOrDefaultAsync(e => e.UserId == userId,cancellationToken);
            return res;
        }
    }
}
