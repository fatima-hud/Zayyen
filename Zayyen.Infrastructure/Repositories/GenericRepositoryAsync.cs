using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Zayyen.Database;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Infrastructure.Repositories
{
    public class GenericRepositoryAsync<T> : IGenericRepositoryAsync<T> where T : class
    {

        protected ApplicationDbContext _dbContext { get; set; }
        
        public GenericRepositoryAsync(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IQueryable<T> GetTableAsTracking()
        {
            return _dbContext.Set<T>().AsQueryable();
        }
        public IQueryable<T> GetTableNoTracking()
        {
            return _dbContext.Set<T>().AsNoTracking().AsQueryable();
        }
        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }
        public virtual async Task AddAsync(T entity, CancellationToken cancellationToken)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        public virtual async Task AddRangeAsync(ICollection<T> entities,CancellationToken cancellationToken)
        {
            await _dbContext.Set<T>().AddRangeAsync(entities);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        public virtual async Task UpdateAsync(
     T entity,
     CancellationToken cancellationToken)
        {
            _dbContext.Set<T>().Update(entity);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        public virtual async Task UpdateRangeAsync(
            ICollection<T> entities,
            CancellationToken cancellationToken)
        {
            _dbContext.Set<T>().UpdateRange(entities);

            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        public virtual async Task DeleteAsync(T entity,CancellationToken cancellationToken)
        {
            _dbContext.Set<T>().Remove(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        public virtual async Task DeleteRangeAsync(ICollection<T> entities,CancellationToken cancellationToken)
        {
            foreach (var entity in entities)
            {
                _dbContext.Entry(entity).State = EntityState.Deleted;
            }
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
        public async Task<IDbContextTransaction> BeginTransactionAsync()
        {
            return await _dbContext.Database.BeginTransactionAsync();
        }
        public async Task CommitAsync()
        {
            await _dbContext.Database.CommitTransactionAsync();
        }
        public async Task RollBackAsync()
        {
            await _dbContext.Database.RollbackTransactionAsync();
        }
   
    }
}
