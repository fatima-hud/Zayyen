using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Commands.RejectStoreRequest
{
    public class RejectStoreRequestCommandHandler : IRequestHandler<RejectStoreRequestCommand, Result<ResponseRejectedStoreRequestDto>>
    {

      
        private readonly IStoreRepository _storeRepository;
    
        private readonly IAesEncryptionService _aesEncryptionService;

        public RejectStoreRequestCommandHandler(IStoreRepository storeRepository, IAesEncryptionService aesEncryptionService)
        {
            _storeRepository = storeRepository;
            _aesEncryptionService = aesEncryptionService;
        }

        public async Task<Result<ResponseRejectedStoreRequestDto>> Handle(RejectStoreRequestCommand command, CancellationToken cancellationToken)
        {
            var dto = command.Dto;

            var request = await _storeRepository.GetByIdAsync(dto.RequestId, cancellationToken);
            if (request == null)
            {
                return Result<ResponseRejectedStoreRequestDto>.NotFound("الطلب غير موجود");
            }
            if (request.StoreStatus == enStoreStatus.Approved)
            {
                return Result<ResponseRejectedStoreRequestDto>.BadRequest("هذا المتجر تم قبوله مسبقا");
            }
            if (request.StoreStatus == enStoreStatus.Rejected)
            {
                return Result<ResponseRejectedStoreRequestDto>.BadRequest("هذا المتجر تم رفضه مسبقا");
            }
            if (request.StoreStatus == enStoreStatus.Cancelled)
            {
                return Result<ResponseRejectedStoreRequestDto>.BadRequest("هذا المتجر تم الغاؤه مسبقا");
            }
            if (request.StoreStatus == enStoreStatus.Deleted)
            {
                return Result<ResponseRejectedStoreRequestDto>.BadRequest("هذا المتجر تم حذفه مسبقا");
            }

            var rejectedTime = DateTime.UtcNow;
            request.RejectedAt = rejectedTime;
            request.StoreStatus = enStoreStatus.Rejected;
            request.IsActive = false;
            request.Note = dto.RejectionReason;

            var ret = new ResponseRejectedStoreRequestDto
            {
                RequestId = request.Id,
                StoreName = request.StoreName,
                RejectedAt = rejectedTime,
                Status = enStoreStatus.Rejected,
                Note = dto.RejectionReason
            };

            await _storeRepository.UpdateAsync(request, cancellationToken);
            return Result<ResponseRejectedStoreRequestDto>.Success(ret, "الطلب تم رفضه بنجاح");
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
