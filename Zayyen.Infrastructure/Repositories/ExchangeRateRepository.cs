namespace Zayyen.Infrastructure.Repositories
{
    public class ExchangeRateRepository : GenericRepositoryAsync<ExchangeRate>, IExchangeRateRepository
    {
        public ExchangeRateRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<ExchangeRate?> GetLastRateAsync()
        {
            var res = await _dbContext.ExchangeRates.OrderByDescending(r => r.CreatedAt).FirstOrDefaultAsync();
            return res;
        }
    }
}
