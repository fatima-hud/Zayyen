using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Services.Images;

namespace Zayyen.Application.Stores.Queries.GetAllStores
{
    public class GetAllStoresQueryHandler : IRequestHandler<GetAllStoresQuery, Result<List<ResponseStoreDto>>>
    {

        private readonly IStoreRepository _storeRepository;

        public GetAllStoresQueryHandler(IStoreRepository storeRepository)
        {
            _storeRepository = storeRepository;
        }

        public async Task<Result<List<ResponseStoreDto>>> Handle(GetAllStoresQuery command, CancellationToken cancellationToken)
        {


            var stores = await _storeRepository.GetAllActiveStoreAsync();
            var ret = new List<ResponseStoreDto>();
            if (stores == null || !stores.Any())
            {
                return Result<List<ResponseStoreDto>>.Success(ret);
            }

            ret = stores.Select(e => new ResponseStoreDto
            {
                Id = e.Id,
                StoreName = e.StoreName,
                StorePhoneNumber = e.PhoneNumber,
                Address = e.Address,
                Description = e.Description,
                StoreEmail = e.Email,
                Logo = e.Logo,
                FeaturedImage = e.FeaturedImage,
                WorkingHoursStart = e.WorkingHoursStart,
                WorkingHoursEnd = e.WorkingHoursEnd,
                IsActive = e.IsActive
            }).ToList();

            return Result<List<ResponseStoreDto>>.Success(ret);
        }


    }
}
