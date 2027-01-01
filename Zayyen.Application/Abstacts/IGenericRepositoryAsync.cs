using Microsoft.EntityFrameworkCore.Storage;
namespace Zayyen.Infrastructure.InfrastructureBases
 {
    public interface IGenericRepositoryAsync <T >
     {
        IQueryable <T > GetTableNoTracking();
        IQueryable <T > GetTableAsTracking();
        Task <T ? > GetByIdAsync(int id,CancellationToken cancellationToken);
        Task DeleteRangeAsync(ICollection <T > entities,CancellationToken cancellationToken);
        Task AddAsync(T entity,CancellationToken cancellationToken);
        Task AddRangeAsync(ICollection <T > entities,CancellationToken cancellationToken);
        Task UpdateAsync(T entity,CancellationToken cancellationToken);
        Task UpdateRangeAsync(ICollection <T > entities,CancellationToken cancellationToken);
        Task DeleteAsync(T entity,CancellationToken cancellationToken);
        Task <IDbContextTransaction > BeginTransactionAsync();
        Task CommitAsync();
        Task RollBackAsync();
        Task SaveChangesAsync();
    }
}
