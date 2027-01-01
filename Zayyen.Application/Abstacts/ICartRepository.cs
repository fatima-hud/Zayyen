using Zayyen.Core.Entity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface ICartRepository : IGenericRepositoryAsync<Cart>
    {
        Task<Cart> GetCartByUserIdAsync(string userId,CancellationToken cancellationToken);
    }
}
