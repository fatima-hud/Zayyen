using Zayyen.Application.Dto.Role.Response;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Queries.GetAllRolesByUser
{
    public class GetAllRolesByUserQueryHandler : IRequestHandler<GetAllRolesByUserQuery, Result<List<ResponseGetRolesByUserDto>>>
    {

        private readonly UserManager<User> _userManager;
        private readonly IAesEncryptionService _aesEncryptionService;
        private readonly IRoleRepository _roleRepository;

        public GetAllRolesByUserQueryHandler(UserManager<User> userManager, IAesEncryptionService aesEncryptionService, IRoleRepository roleRepository)
        {
            _userManager = userManager;
            _aesEncryptionService = aesEncryptionService;
            _roleRepository = roleRepository;
        }

        public async Task<Result<List<ResponseGetRolesByUserDto>>> Handle(GetAllRolesByUserQuery command, CancellationToken cancellationToken)
        {
            var userId = command.UserId;

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || user.IsDeleted)
            {
                return Result<List<ResponseGetRolesByUserDto>>.NotFound("المستخدم غير موجود");
            }

            var roleNames = await _userManager.GetRolesAsync(user);
            var roles = await _roleRepository.GetRolesByUserAsync(userId);
            return Result<List<ResponseGetRolesByUserDto>>.Success(roles);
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
