using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IExchangeRateRepository : IGenericRepositoryAsync<ExchangeRate>
    {
        Task<ExchangeRate?> GetLastRateAsync(CancellationToken cancellationToken);
    }
}
