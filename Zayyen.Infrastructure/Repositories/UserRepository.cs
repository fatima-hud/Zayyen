using Zayyen.Application.Dto.Role.Response;
using Zayyen.Application.Dto.User;
using Zayyen.Core.Entity.Identity;
using Zayyen.Core.Enums;

namespace Zayyen.Infrastructure.Repositories
{
    public class UserRepository : GenericRepositoryAsync<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<List<ResponseGetActiveUserDto>> GetActiveUsersAsync()
        {
            var result = await (
                from user in _dbContext.Users
                join userRole in _dbContext.UserRoles
                    on user.Id equals userRole.UserId
                join role in _dbContext.Roles
                    on userRole.RoleId equals role.Id
                where !user.IsBanned &&
                      !user.IsDeleted &&
                      user.EmailConfirmed
                select new
                {
                    user,
                    role
                }
            ).ToListAsync();

            return result
                .GroupBy(x => x.user.Id)
                .Select(g => new ResponseGetActiveUserDto
                {
                    Id = g.Key,
                    FirstName = g.First().user.FirstName,
                    LastName = g.First().user.LastName,
                    UserName = g.First().user.UserName,
                    BirthDate = g.First().user.BirthDate,
                    Email = g.First().user.Email,
                    Gender = g.First().user.Gender,
                    PhoneNumber = g.First().user.PhoneNumber,
                    ProfilePhoto = g.First().user.ProfilePhoto,
                    Roles = g.Select(x => new ResponseGetRolesByUserDto
                    {
                        RoleId = x.role.Id,
                        RoleName = x.role.Name
                    }).ToList()
                })
                .ToList();
        }

        public async Task<List<UserRefreshToken>> GetAllRefreshTokenByUserIdAsync(string userId)
        {
            var refreshTokens = await _dbContext.UserRefreshTokens
                .Where(e => e.UserId == userId && !e.IsRevoked && DateTime.UtcNow <= e.ExpiresOn)
                .ToListAsync();
            return refreshTokens;
        }

        public async Task<List<User>> GetBannedUsersAsync()
        {
            var ret = await _dbContext.Users.Where(u => u.IsBanned).ToListAsync();
            return ret;
        }

        public async Task<string> GetFullNameAsync(string userId)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            var fullName = user.FirstName + "" + user.LastName;
            return fullName;
        }

        public async Task<string> GetNationalIdBackImageByUser(int storeId)
        {
            var image = await _dbContext.Documents
                .FirstOrDefaultAsync(e => e.StoreId == storeId && e.FileType == enFileDocumentType.NationalIdBackImage);
            return image != null ? image.FilePath : null;
        }

        public async Task<string> GetNationalIdFrontImageByUser(int storeId)
        {
            var image = await _dbContext.Documents
                .FirstOrDefaultAsync(e => e.StoreId == storeId && e.FileType == enFileDocumentType.NationalIdFrontImage);
            return image != null ? image.FilePath : null;
        }

        public Task<List<string>> GetRolesByStoreIdAsync(string userId, int storeId)
        {
            throw new NotImplementedException();
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            var res = await _dbContext.Users
                .FirstOrDefaultAsync(e => e.Email == email && !e.IsBanned && !e.IsDeleted);
            return res;
        }

        public async Task<User?> GetActiveUserByEmailAsync(string email, CancellationToken cancellationToken)
        {
            var res = await _dbContext.Users
                .FirstOrDefaultAsync(e =>
                    e.Email == email &&
                    !e.IsDeleted, cancellationToken);
            return res;
        }

        public async Task<User> GetUserByPhoneNumberAsync(string phoneNumber)
        {
            var res = await _dbContext.Users
                .FirstOrDefaultAsync(e => e.PhoneNumber == phoneNumber && !e.IsBanned && !e.IsDeleted);
            return res;
        }

        public async Task<bool> PhoneNumberHasFoundAsync(string phoneNumber, CancellationToken cancellationToken)
        {
            var user = await _dbContext.Users
                .FirstOrDefaultAsync(e => e.PhoneNumber == phoneNumber && !e.IsDeleted, cancellationToken);
            if (user != null) return true;
            return false;
        }

        public async Task<User?> GetActiveUserByUserNameAsync(string userName, CancellationToken cancellationToken)
        {
            var res = await _dbContext.Users
                .FirstOrDefaultAsync(e =>
                    e.UserName == userName &&
                    !e.IsDeleted, cancellationToken);
            return res;
        }

        public async Task<bool> AddCodeAsync(string userId, string code, CancellationToken cancellationToken)
        {
            var user = await _dbContext.Users.FindAsync(userId);
            if (user == null)
                return false;
            var now = DateTime.UtcNow;
            var expiry = now.AddMinutes(5);

            user.ResetPasswordCode = code;
            user.ResetPasswordCodeExpiry = expiry;
            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}