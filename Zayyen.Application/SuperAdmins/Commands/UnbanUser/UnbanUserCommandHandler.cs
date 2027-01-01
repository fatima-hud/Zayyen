using Zayyen.Application.Services.AesEncryption;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Commands.UnbanUser
{
    public class UnbanUserCommandHandler : IRequestHandler<UnbanUserCommand, Result<bool>>
    {

        private readonly UserManager<User> _userManager;
        private readonly IStoreRepository _storeRepository;
        private readonly IAesEncryptionService _aesEncryptionService;

        public UnbanUserCommandHandler(UserManager<User> userManager, IStoreRepository storeRepository, IAesEncryptionService aesEncryptionService)
        {
            _userManager = userManager;
            _storeRepository = storeRepository;
            _aesEncryptionService = aesEncryptionService;
        }

        public async Task<Result<bool>> Handle(UnbanUserCommand command, CancellationToken cancellationToken)
        {
            var userId = command.UserId;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
                return Result<bool>.NotFound("مستخدم غير موجود");
            if (!user.IsBanned)
                return Result<bool>.BadRequest("المستخدم غير محظور");

            user.IsBanned = false;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
                return Result<bool>.Failure("فشل في فك الحظر");

            var store = await _storeRepository.GetUnActiveStoreByAdminAsync(userId);
            if (store != null)
            {
                store.IsActive = true;
                await _storeRepository.SaveChangesAsync();
            }

            return Result<bool>.Success(true, "تم فك الحظر بنجاح");
        }

        private string DecryptSafe(string? s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            try
            {
                return _aesEncryptionService.Decrypt(s);
            }
            catch
            {
                return s;
            }
        }
    }
}
