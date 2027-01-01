using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Stores.Queries.GetAllStoresByAdminQuery
{
    public class GetAllStoresByAdminQueryHandler : IRequestHandler<GetAllStoresByAdminQuery, Result<List<ResponseStoreDto>>>
    {

        private readonly IStoreRepository _storeRepository;
        private readonly UserManager<User> _userManager;
        private readonly ICurrentUserService _currentUserService;

        public GetAllStoresByAdminQueryHandler(IStoreRepository storeRepository, UserManager<User> userManager, ICurrentUserService currentUserService)
        {
            _storeRepository = storeRepository;
            _userManager = userManager;
            _currentUserService = currentUserService;
        }

        public async Task<Result<List<ResponseStoreDto>>> Handle(GetAllStoresByAdminQuery command, CancellationToken cancellationToken)
        {
            var ownerId = _currentUserService.UserId;
            if (ownerId == null)
            {
                return Result<List <ResponseStoreDto>>.UnAuthorized("غير مصرح");
            }

            var user = await _userManager.FindByIdAsync(ownerId);
            if (user == null)
            {
                return Result<List<ResponseStoreDto>>.NotFound("مستخدم غير موجود");
            }
            if (!await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return Result<List<ResponseStoreDto>>.BadRequest("مستخدم ليس ادمن");
            }

            var stores = await _storeRepository.GetAllStoresByAdminAsync(ownerId,  cancellationToken);
            if (stores == null || stores.Count==0)
            {
                return Result<List<ResponseStoreDto>>.NotFound("متجر غير موجود");
            }

            var ret = stores.Select(store=> new ResponseStoreDto
            {
                Id = store.Id,
                StoreName = store.StoreName,
                StoreEmail = store.Email,
                StorePhoneNumber = store.PhoneNumber,
                Address = store.Address,
                Description = store.Description,
                IsActive = store.IsActive,
                Logo = store.Logo,
                FeaturedImage = store.FeaturedImage,
                WorkingHoursEnd = store.WorkingHoursEnd,
                WorkingHoursStart = store.WorkingHoursStart,
              
            }).ToList();

            return Result<List<ResponseStoreDto>>.Success(ret);
        }


    }
}
