using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Services.AesEncryption;


namespace Zayyen.Application.SuperAdmins.Queries.GetAllPendingStoreRequests
{
    public class GetAllPendingStoreRequestsQueryHandler : IRequestHandler<GetAllPendingStoreRequestsQuery, Result<List<ResponsePendingStoreDto>>>
    {


        private readonly IStoreRepository _storeRepository;

        private readonly IAesEncryptionService _aesEncryptionService;

        public GetAllPendingStoreRequestsQueryHandler(IStoreRepository storeRepository, IAesEncryptionService aesEncryptionService)
        {
            _storeRepository = storeRepository;
            _aesEncryptionService = aesEncryptionService;
        }

        public async Task<Result<List<ResponsePendingStoreDto>>> Handle(GetAllPendingStoreRequestsQuery command, CancellationToken cancellationToken)
        {


            var stores = await _storeRepository.GetAllPendingStoreAsync();
            if (stores == null)
            {
                return Result<List<ResponsePendingStoreDto>>.NotFound("لا يوجد طلبات قيد الانتظار");
            }

            var ret = stores.Select(e => new ResponsePendingStoreDto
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
                // Latitude = e.Latitude,
                // Longitude = e.Longitude,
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
