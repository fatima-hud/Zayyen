namespace Zayyen.Infrastructure.Repositories
{
    public class ExchangeRateRepository : GenericRepositoryAsync<ExchangeRate>, IExchangeRateRepository
    {
        public ExchangeRateRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<ExchangeRate?> GetLastRateAsync(CancellationToken cancellationToken)
        {
            var res = await _dbContext.ExchangeRates.OrderByDescending(r => r.CreatedAt).FirstOrDefaultAsync(cancellationToken);
            return res;
        }
    }
}
