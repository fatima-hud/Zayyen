using Zayyen.Application.Dto.User;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IUserRepository : IGenericRepositoryAsync<User>
    {
        Task<bool> PhoneNumberHasFoundAsync(string phoneNumber,CancellationToken cancellationToken=default);
        Task<string> GetFullNameAsync(string userId);
        Task<List<string>> GetRolesByStoreIdAsync(string userId, int storeId);
        Task<List<UserRefreshToken>> GetAllRefreshTokenByUserIdAsync(string userId);
        Task<string> GetNationalIdFrontImageByUser(int storeId);
        Task<string> GetNationalIdBackImageByUser(int storeId);
        Task<User> GetUserByPhoneNumberAsync(string phoneNumber);
        Task<User> GetUserByEmailAsync(string email);
        Task<List<ResponseGetActiveUserDto>> GetActiveUsersAsync();
        Task<List<User>> GetBannedUsersAsync();
        Task<User?> GetActiveUserByEmailAsync(string email,CancellationToken cancellationToken=default);
        Task<User?> GetActiveUserByUserNameAsync(string userName,CancellationToken cancellationToken=default);
        Task<bool> AddCodeAsync(string userId, string code,CancellationToken cancellationToken=default);
    }

}
