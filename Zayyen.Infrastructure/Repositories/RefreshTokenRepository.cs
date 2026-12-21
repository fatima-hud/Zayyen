
using Zayyen.Core.Entity.Identity;
using Microsoft.EntityFrameworkCore;
using Zayyen.Database;
using Zayyen.Infrastructure.Abstracts;
using Zayyen.Infrastructure.Repositories;

public class RefreshTokenRepository
    : GenericRepositoryAsync<UserRefreshToken>,
      IRefreshTokenRepository
{
    private readonly ApplicationDbContext _dbContext;

    public RefreshTokenRepository(ApplicationDbContext dbContext)
        : base(dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<UserRefreshToken?> GetByRefreshTokenAsync(string refreshToken,CancellationToken cancellationToken = default) 
    {
        return await _dbContext.UserRefreshTokens
            .Include(rt => rt.User)
            .Where(
                rt => rt.RefreshToken == refreshToken
               )
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<List<UserRefreshToken>> GetByUserIdAsync( string userId, CancellationToken cancellationToken = default)  
    {
        return await _dbContext.UserRefreshTokens
            .Where(rt => rt.UserId == userId)
            .ToListAsync(cancellationToken);
    }

    public async Task<bool> IsRefreshTokenValidAsync(string refreshToken, string userId,CancellationToken cancellationToken = default)
    {
        var token = await GetByRefreshTokenAsync(
            refreshToken, cancellationToken);

        return token != null
            && token.UserId == userId
            && token.IsActive
            && token.RevokeOn == null;
    }

    public async Task RevokeRefreshTokenAsync(string refreshToken,CancellationToken cancellationToken = default)
    {
        var token = await GetByRefreshTokenAsync(
            refreshToken, cancellationToken);

        if (token == null)
            return;

        token.Revoke();

        await UpdateAsync(token, cancellationToken);
    }

    public async Task RevokeAllRefreshTokensAsync(string userId,CancellationToken cancellationToken = default)
    {
        var tokens = await GetByUserIdAsync(
            userId, cancellationToken);

        foreach (var token in tokens.Where(t => t.IsActive))
        {
            token.Revoke();
        }

        await UpdateRangeAsync(tokens, cancellationToken);
    }

    public async Task CleanExpiredRefreshTokensAsync(CancellationToken cancellationToken = default)
    {
        var retentionDate = DateTime.UtcNow.AddDays(-30);

        await _dbContext.UserRefreshTokens
            .Where(rt =>
                rt.ExpiresOn < retentionDate ||
                (rt.IsRevoked && rt.RevokeOn < retentionDate))
            .ExecuteDeleteAsync(cancellationToken);
    }

   
}
