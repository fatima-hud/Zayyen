using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Stores.Queries.GetStoreByAdmin
{
    public class GetStoreByAdminQueryHandler : IRequestHandler<GetStoreByAdminQuery, Result<ResponseOwnerStoreDto>>
    {

        private readonly IStoreRepository _storeRepository;
        private readonly UserManager<User> _userManager;
        private readonly ICurrentUserService _currentUserService;

        public GetStoreByAdminQueryHandler(IStoreRepository storeRepository, UserManager<User> userManager, ICurrentUserService currentUserService)
        {
            _storeRepository = storeRepository;
            _userManager = userManager;
            _currentUserService = currentUserService;
        }

        public async Task<Result<ResponseOwnerStoreDto>> Handle(GetStoreByAdminQuery command, CancellationToken cancellationToken)
        {
            var ownerId = _currentUserService.UserId;
            if (ownerId == null)
            {
                return Result<ResponseOwnerStoreDto>.UnAuthorized("غير مصرح");
            }

            var user = await _userManager.FindByIdAsync(ownerId);
            if (user == null)
            {
                return Result<ResponseOwnerStoreDto>.NotFound("مستخدم غير موجود");
            }
            if (!await _userManager.IsInRoleAsync(user, "Admin"))
            {
                return Result<ResponseOwnerStoreDto>.BadRequest("مستخدم ليس ادمن");
            }

            var store = await _storeRepository.GetStoreByAdminAsync(ownerId, command.StoreId, cancellationToken);
            if (store == null)
            {
                return Result<ResponseOwnerStoreDto>.NotFound("متجر غير موجود");
            }

            var ret = new ResponseOwnerStoreDto
            {
                Id = store.Id,
                StoreName = store.StoreName,
                StoreEmail = store.Email,
                StorePhoneNumber = store.PhoneNumber,
                Address = store.Address,
                Description = store.Description,
                IsActive = store.IsActive,
                Latitude = store.Latitude,
                Longitude = store.Longitude,
                Logo = store.Logo,
                FeaturedImage = store.FeaturedImage,
                WorkingHoursEnd = store.WorkingHoursEnd,
                WorkingHoursStart = store.WorkingHoursStart,
                StoreStatus = store.StoreStatus,
                CreatedAt = store.CreatedAt,
                ApprovedAt = store.ApprovedAt,
                RejectedAt = store.RejectedAt,
                IsDeleted = store.IsDeleted,
                DeletedAt = store.DeletedAt,
                Note = store.Note,
            };

            return Result<ResponseOwnerStoreDto>.Success(ret);
        }


    }
}
