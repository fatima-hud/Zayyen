using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.Emails;
using Zayyen.Application.Services.Images;

namespace Zayyen.Application.StoreRequests.Queries.GetAllRequestStoresByUser
{
    public class GetAllRequestStoresByUserQueryHandler : IRequestHandler<GetAllRequestStoresByUserQuery, Result<List<ResponseOwnerStoreDto>>>
    {

       
        private readonly IStoreRepository _storeRepository;
        private readonly ICurrentUserService _currentUserService;

        public GetAllRequestStoresByUserQueryHandler(IStoreRepository storeRepository, ICurrentUserService currentUserService)
        {
            _storeRepository = storeRepository;
            _currentUserService = currentUserService;
        }

        public async Task<Result<List<ResponseOwnerStoreDto>>> Handle(GetAllRequestStoresByUserQuery command, CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;
            if (userId is null)
            {
                return Result<List<ResponseOwnerStoreDto>>.UnAuthorized("User not authenticated");
            }

            var res = await _storeRepository.GetAllRequestStoresByUserAsync(userId);
            var ret = new List<ResponseOwnerStoreDto>();
            if (res == null)
            {
                return Result<List<ResponseOwnerStoreDto>>.Success(ret);
            }

            ret = res.Select(e => new ResponseOwnerStoreDto
            {
                Id = e.Id,
                StoreName = e.StoreName,
                StoreEmail = e.Email,
                StorePhoneNumber = e.PhoneNumber,
                Address = e.Address,
                StoreStatus = e.StoreStatus,
                Description = e.Description,
                WorkingHoursStart = e.WorkingHoursStart,
                WorkingHoursEnd = e.WorkingHoursEnd,
                CreatedAt = e.CreatedAt,
                ApprovedAt = e.ApprovedAt,
                IsDeleted = e.IsDeleted,
                DeletedAt = e.DeletedAt,
                FeaturedImage = e.FeaturedImage,
                Logo = e.Logo,
                IsActive = e.IsActive,
                Note = e.Note,
                RejectedAt = e.RejectedAt,
            }).ToList();

            return Result<List<ResponseOwnerStoreDto>>.Success(ret);
        }


    }
}
