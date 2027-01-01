using Zayyen.Application.Dto.Store.Response;
using Zayyen.Core.Enums;
namespace Zayyen.Infrastructure.Repositories
{
    public class StoreRepository : GenericRepositoryAsync<Store>, IStoreRepository
    {
        public StoreRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<bool> IsNameExistAsync(string name)
        {
            var res = await _dbContext.Stores.FirstOrDefaultAsync(e => e.StoreName.ToLower() == name && e.StoreStatus != enStoreStatus.Rejected && e.StoreStatus != enStoreStatus.Cancelled && e.StoreStatus != enStoreStatus.Deleted);
            return res != null;
        }
        public async Task<bool> IsUserExistByIdAndStatueApprovedAsync(string Id)
        {
            var res = await _dbContext.Stores.FirstOrDefaultAsync(e => e.OwnerId == Id && e.StoreStatus == enStoreStatus.Approved);
            return res != null;
        }
        public async Task<bool> IsUserHasPendingStoreAsync(string userId)
        {
            var res = await _dbContext.Stores.FirstOrDefaultAsync(e => e.OwnerId == userId && e.StoreStatus == enStoreStatus.Pending);
            return res != null;
        }
        public async Task<List<Store>> GetAllPendingStoreAsync()
        {
            var stors = await _dbContext.Stores.Where(e => e.StoreStatus == enStoreStatus.Pending && !e.IsActive).ToListAsync();
            return stors;
        }
        public async Task<List<Store>> GetAllActiveStoreAsync()
        {
            var stores = await _dbContext.Stores.Where(e => e.StoreStatus == enStoreStatus.Approved && e.IsActive).ToListAsync();
            return stores;
        }
        public async Task<Store> GetStoreByAdminAsync(string ownerId, int storeId, CancellationToken cancellationToken)
        {
            var store = await _dbContext.Stores.FirstOrDefaultAsync(e => e.OwnerId == ownerId && e.IsActive && e.Id == storeId, cancellationToken);
            return store;
        }
        public async Task<Store> GetUnActiveStoreByAdminAsync(string ownerId)
        {
            var store = await _dbContext.Stores.FirstOrDefaultAsync(e => e.OwnerId == ownerId && e.StoreStatus == enStoreStatus.Approved);
            return store;
        }
        public async Task<bool> IsNameExistAsync(string name, int storeId)
        {
            var res = await _dbContext.Stores.FirstOrDefaultAsync(e => e.StoreName.ToLower() == name && e.StoreStatus != enStoreStatus.Rejected && e.StoreStatus != enStoreStatus.Cancelled && e.StoreStatus != enStoreStatus.Deleted && e.Id != storeId);
            return res != null;
        }
        public async Task<List<Store>> GetAllRequestStoresByUserAsync(string userId)
        {
            var res = await _dbContext.Stores.IgnoreQueryFilters().Where(e => e.OwnerId == userId).ToListAsync();
            return res;
        }
        public async Task<List<Store>> GetAllRequestStoreByFilter(enStoreStatus storeStatus, int pageNumber, int pageSize)
        {
            var stors = await _dbContext.Stores.IgnoreQueryFilters().Where(e => e.StoreStatus == storeStatus).OrderByDescending(e => e.CreatedAt).Skip(pageSize * (pageNumber - 1)).Take(pageSize).ToListAsync();
            return stors;
        }
        public async Task<List<Store>> GetFilterRequestStoresByUserAsync(string userId, enStoreStatus storeStatus)
        {
            var res = await _dbContext.Stores.IgnoreQueryFilters().Where(e => e.OwnerId == userId && e.StoreStatus == storeStatus).ToListAsync();
            return res;
        }
        public async Task<bool> IsPhoneNumberExistAsync(string phoneNumber)
        {
            var res = await _dbContext.Stores.AnyAsync(e => e.PhoneNumber == phoneNumber && e.StoreStatus != enStoreStatus.Rejected && e.StoreStatus != enStoreStatus.Cancelled && e.StoreStatus != enStoreStatus.Deleted);
            return res;
        }
        public async Task<bool> IsEmailExistAsync(string email)
        {
            var checkEmail = email.Trim().ToLower();
            var res = await _dbContext.Stores.AnyAsync(e => e.Email.ToLower() == checkEmail && e.StoreStatus != enStoreStatus.Rejected && e.StoreStatus != enStoreStatus.Cancelled && e.StoreStatus != enStoreStatus.Deleted);
            return res;
        }
        public async Task<List<StoreCoordinates>> GetStoreLocationAsync(List<int> ids)
        {
            var res = await _dbContext.Stores.AsNoTracking()
            .Where(s => ids.Contains(s.Id))
            .Select(s => new StoreCoordinates(s.Id, s.Latitude, s.Longitude))
            .ToListAsync();
            return res;
        }

        public async Task<List<Store>> GetAllStoresByAdminAsync(string ownerId, CancellationToken cancellationToken)
        {
            var stores = await _dbContext.Stores.Where(e => e.OwnerId == ownerId).ToListAsync(cancellationToken);
            return stores;
        }
    }
}
