using Zayyen.Application.Services.AesEncryption;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Commands.RevokeToken
{
    public class RevokeTokenCommandHandler : IRequestHandler<RevokeTokenCommand, Result<bool>>
    {

        private readonly UserManager<User> _userManager;
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        private readonly IStoreRepository _storeRepository;

        private readonly IAesEncryptionService _aesEncryptionService;

        public RevokeTokenCommandHandler(UserManager<User> userManager, IRefreshTokenRepository refreshTokenRepository, IStoreRepository storeRepository, IAesEncryptionService aesEncryptionService)
        {
            _userManager = userManager;
            _refreshTokenRepository = refreshTokenRepository;
            _storeRepository = storeRepository;
            _aesEncryptionService = aesEncryptionService;
        }

        public async Task<Result<bool>> Handle(RevokeTokenCommand command, CancellationToken cancellationToken)
        {
            var userId = command.UserId;

            var trans = await _refreshTokenRepository.BeginTransactionAsync();
            try
            {
                var user = await _userManager.FindByIdAsync(userId);
                if (user == null || user.IsDeleted)
                {
                    return Result<bool>.NotFound("مستخدم غير موجود");
                }
                if (user.IsBanned)
                {
                    return Result<bool>.BadRequest("مستخدم محظور");
                }

                user.IsBanned = true;
                await _refreshTokenRepository.RevokeAllRefreshTokensAsync(userId);
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    await trans.RollbackAsync();
                    return Result<bool>.Failure("فشل في حظر مستخدم");
                }

                var stores = await _storeRepository.GetAllStoresByAdminAsync(userId, cancellationToken);
                if (stores != null || stores.Count > 0)
                {
                    foreach (var store in stores)
                        store.IsActive = false;
                    await _storeRepository.SaveChangesAsync();
                }

                await trans.CommitAsync();
                return Result<bool>.Success(true, "تم حظر المستخدم وإلغاء جميع رموز التحديث");
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result<bool>.Failure("حدث خطا داخلي");
            }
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
