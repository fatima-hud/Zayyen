using Zayyen.Core.Entity;
using Zayyen.Core.Entity.Identity;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Infrastructure.Abstracts
 {
    public interface IRefreshTokenRepository : IGenericRepositoryAsync <UserRefreshToken>
     {
        Task <UserRefreshToken ? > GetByRefreshTokenAsync(string refreshToken,CancellationToken cancellationToken=default);
        Task <List <UserRefreshToken >> GetByUserIdAsync(string userId,CancellationToken cancellationToken=default);
        Task <bool > IsRefreshTokenValidAsync(string refreshToken, string userId,CancellationToken cancellationToken=default);
        Task RevokeRefreshTokenAsync(string refreshToken,CancellationToken cancellationToken=default);
        Task RevokeAllRefreshTokensAsync(string userId,CancellationToken cancellationToken=default);
        Task CleanExpiredRefreshTokensAsync(CancellationToken cancellationToken=default);
    }
}
