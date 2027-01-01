using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Commands.ApproveStoreRequest
{
    public class ApproveStoreRequestCommandHandler : IRequestHandler<ApproveStoreRequestCommand, Result<ResponseApprovedStoreRequestDto>>
    {

        private readonly UserManager<User> _userManager;
        private readonly IStoreRepository _storeRepository;
        private readonly IAesEncryptionService _aesEncryptionService;

        public ApproveStoreRequestCommandHandler(UserManager<User> userManager, IStoreRepository storeRepository, IAesEncryptionService aesEncryptionService)
        {
            _userManager = userManager;
            _storeRepository = storeRepository;
            _aesEncryptionService = aesEncryptionService;
        }

        public async Task<Result<ResponseApprovedStoreRequestDto>> Handle(ApproveStoreRequestCommand command, CancellationToken cancellationToken)
        {
            var requestId = command.RequestId;

            using var trans = await _storeRepository.BeginTransactionAsync();
            try
            {
                var request = await _storeRepository.GetByIdAsync(requestId, cancellationToken);
                if (request == null)
                {
                    return Result<ResponseApprovedStoreRequestDto>.NotFound("الطلب غير موجود");
                }
                if (request.StoreStatus == enStoreStatus.Approved)
                {
                    return Result<ResponseApprovedStoreRequestDto>.BadRequest("هذا المتجر تم قبوله مسبقا");
                }
                if (request.StoreStatus == enStoreStatus.Rejected)
                {
                    return Result<ResponseApprovedStoreRequestDto>.BadRequest("هذا المتجر تم رفضه مسبقا");
                }
                if (request.StoreStatus == enStoreStatus.Cancelled)
                {
                    return Result<ResponseApprovedStoreRequestDto>.BadRequest("هذا المتجر تم الغاؤه مسبقا");
                }
                if (request.StoreStatus == enStoreStatus.Deleted)
                {
                    return Result<ResponseApprovedStoreRequestDto>.BadRequest("هذا المتجر تم حذفه مسبقا");
                }

                var user = await _userManager.FindByIdAsync(request.OwnerId);
                if (user == null)
                    return Result<ResponseApprovedStoreRequestDto>.NotFound("صاحب الطلب غير موجود");

                var res = await _userManager.AddToRoleAsync(user, "Admin");
                if (res.Succeeded)
                {
                    await _userManager.RemoveFromRoleAsync(user, "User");
                }

                var approvedTime = DateTime.UtcNow;
                request.ApprovedAt = approvedTime;
                request.StoreStatus = enStoreStatus.Approved;
                request.IsActive = true;
                await _storeRepository.UpdateAsync(request, cancellationToken);

                var ret = new ResponseApprovedStoreRequestDto
                {
                    StoreName = request.StoreName,
                    ApprovedAt = approvedTime,
                    RequestId = requestId,
                    status = enStoreStatus.Approved
                };

                await trans.CommitAsync();
                return Result<ResponseApprovedStoreRequestDto>.Success(ret, "طلبك تم الموافقة عليه");
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result<ResponseApprovedStoreRequestDto>.Failure($"حدث خطا داخلي {ex.Message}");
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
