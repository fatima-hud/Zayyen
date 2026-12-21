using Zayyen.Application.Dto.RequestStore.Request;
using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Dto.User;
using Zayyen.Core.DtoHelping;
using Zayyen.Core.Results;
using Microsoft.AspNetCore.Http;
namespace Zayyen.Application.Services.Users
 {
    public interface IUserService
     {
        Task <bool > CheckFormPhoneNumberAsync(string phoneNumber);
        Task <Result <string >> UpdateProfilePhoto(string userId, IFormFile file);
        Task <Result > CancelRequestAsync(string userId, int storeId,CancellationToken cancellationToken=default);
        Task <Result <ResponseUpdateRequestStoreDto >> UpdateInfoRequestAsync(string userId, int storeId, RequestUpdateRequestStoreDto request,CancellationToken cancellationToken=default);
        Task <Result <ResponseUserDto >> GetUserAsync(string userId);
        Task <Result <List <ResponseGetActiveUserDto >>> GetActiveUsersAsync();
        Task <Result <List <ResponseUserDto >>> GetBannedUsersAsync();
        Task <Result > DeleteUserAsync(string userId);
        Task <Result <ResponseUserDto >> UpdateUserAsync(string userId, RequestUpdateUserDto request);
    }
}
