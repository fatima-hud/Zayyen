using Zayyen.Application.Dto.SuperAdmin;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Queries.GetDashboardStats
{
    public class GetDashboardStatsQueryHandler : IRequestHandler<GetDashboardStatsQuery, Result<DashboardStatsDto>>
    {

      
        private readonly IAesEncryptionService _aesEncryptionService;
        private readonly ISuperAdminRepository _superAdminRepository;

        public GetDashboardStatsQueryHandler(IAesEncryptionService aesEncryptionService, ISuperAdminRepository superAdminRepository)
        {
            _aesEncryptionService = aesEncryptionService;
            _superAdminRepository = superAdminRepository;
        }

        public async Task<Result<DashboardStatsDto>> Handle(GetDashboardStatsQuery command, CancellationToken cancellationToken)
        {
            var range = command.Range;

            var res = await _superAdminRepository.GetDashboardStatsAsync(range);
            return Result<DashboardStatsDto>.Success(res);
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
