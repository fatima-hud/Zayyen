using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Stores.Commands.UpdateStoreLocation
{
    public class UpdateStoreLocationCommandHandler : IRequestHandler<UpdateStoreLocationCommand, Result<ResponseStoreLocationDto>>
    {

        private readonly IStoreRepository _storeRepository;
        private readonly ICurrentUserService _currentUserService;

        public UpdateStoreLocationCommandHandler(IStoreRepository storeRepository, ICurrentUserService currentUserService)
        {
            _storeRepository = storeRepository;
            _currentUserService = currentUserService;
        }

        public async Task<Result<ResponseStoreLocationDto>> Handle(UpdateStoreLocationCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId is null)
            {
                return Result<ResponseStoreLocationDto>.UnAuthorized("user not authorize");
            }

            var store = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId, cancellationToken);
            if (store == null)
                return Result<ResponseStoreLocationDto>.NotFound("متجر غير موجود");

            store.Latitude = request.Latitude;
            store.Longitude = request.Longitude;
            await _storeRepository.UpdateAsync(store, cancellationToken);

            return Result<ResponseStoreLocationDto>.Success(new ResponseStoreLocationDto
            {
                Latitude = request.Latitude,
                Longitude = request.Longitude
            });
        }


    }
}
