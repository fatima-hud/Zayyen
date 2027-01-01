using Zayyen.Application.Services.AesEncryption;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Commands.RemoveRole
{
    public class RemoveRoleCommandHandler : IRequestHandler<RemoveRoleCommand, Result>
    {

        private readonly UserManager<User> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IStoreRepository _storeRepository;
        private readonly IAesEncryptionService _aesEncryptionService;

        public RemoveRoleCommandHandler(UserManager<User> userManager, RoleManager<IdentityRole> roleManager, IStoreRepository storeRepository, IAesEncryptionService aesEncryptionService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _storeRepository = storeRepository;
            _aesEncryptionService = aesEncryptionService;
        }

        public async Task<Result> Handle(RemoveRoleCommand dto, CancellationToken cancellationToken)
        {
          
            if (dto.Role == "SuperAdmin")
            {
                return Result.BadRequest("لا يمكن إزالة دور سوبر ادمن");
            }

            var user = await _userManager.FindByIdAsync(dto.UserId);
            if (user == null || user.IsDeleted || !await _roleManager.RoleExistsAsync(dto.Role))
            {
                return Result.NotFound("المستخدم او الدور غير موجود");
            }

            var stores = await _storeRepository.GetAllStoresByAdminAsync(dto.UserId, cancellationToken);
            if (stores.Count > 0 && dto.Role == "Admin")
            {
                return Result.BadRequest("المستخدم لديه متجر، لا يمكن إلغاء دوره");
            }

            if (!await _userManager.IsInRoleAsync(user, dto.Role))
            {
                return Result.BadRequest("المستخدم لا يملك هذا الدور");
            }

            var res = await _userManager.RemoveFromRoleAsync(user, dto.Role);
            if (!res.Succeeded)
            {
                return Result.BadRequest("لم يتم إزالة الدور");
            }

            return Result.Success("تم إزالة الدور بنجاح");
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
