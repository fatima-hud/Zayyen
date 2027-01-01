using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Services.AesEncryption;
using Zayyen.Infrastructure.Abstracts;


namespace Zayyen.Application.SuperAdmins.Queries.GetStoreRequestsByFilter
{
    public class GetStoreRequestsByFilterQueryHandler : IRequestHandler<GetStoreRequestsByFilterQuery, Result<List<ResponsePendingStoreDto>>>
    {

     
        private readonly IStoreRepository _storeRepository;
        private readonly IAesEncryptionService _aesEncryptionService;

        public GetStoreRequestsByFilterQueryHandler(IStoreRepository storeRepository, IAesEncryptionService aesEncryptionService)
        {
            _storeRepository = storeRepository;
            _aesEncryptionService = aesEncryptionService;
        }

        public async Task<Result<List<ResponsePendingStoreDto>>> Handle(GetStoreRequestsByFilterQuery command, CancellationToken cancellationToken)
        {
            var storeStatus = command.StoreStatus;
            var pageNumber = command.PageNumber;
            var pageSize = command.PageSize;

            var stores = await _storeRepository.GetAllRequestStoreByFilter(storeStatus, pageNumber, pageSize);
            var ret = new List<ResponsePendingStoreDto>();
            if (stores == null)
            {
                return Result<List<ResponsePendingStoreDto>>.Success(ret);
            }

            ret = stores.Select(e => new ResponsePendingStoreDto
            {
                Id = e.Id,
                OwnerId = e.OwnerId,
                StoreName = e.StoreName,
                StoreStatus = e.StoreStatus,
                Address = e.Address,
                PhoneNumber = e.PhoneNumber,
                Email = e.Email,
                WorkingHoursStart = e.WorkingHoursStart,
                WorkingHoursEnd = e.WorkingHoursEnd,
                CreatedAt = e.CreatedAt,
                IsActive = e.IsActive,
                Description = e.Description,
                Logo = e.Logo,
                FeaturedImage = e.FeaturedImage
            }).ToList();

            return Result<List<ResponsePendingStoreDto>>.Success(ret);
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
