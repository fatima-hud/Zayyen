using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IRatingRepository : IGenericRepositoryAsync<Rating>
    {
        Task<Rating> GetUserRatingForProductAsync(string userId, int productId);
    }
}
