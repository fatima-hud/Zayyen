using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.StoreFollowers.Queries.GetFollowedStores;

public class GetFollowedStoresQueryHandler : IRequestHandler<GetFollowedStoresQuery, Result<List<ResponseStoreDto>>>
{
    private readonly IStoreFollowerRepository _storeFollowerRepository;
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public GetFollowedStoresQueryHandler(
        IStoreFollowerRepository storeFollowerRepository,
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _storeFollowerRepository = storeFollowerRepository;
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseStoreDto>>> Handle(GetFollowedStoresQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseStoreDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result<List<ResponseStoreDto>>.NotFound("المستخدم غير موجود");
        }

        var res = await _storeFollowerRepository.GetStoreFollowByUserAsync(userId);
        if (res == null)
        {
            return Result<List<ResponseStoreDto>>.Success(new List<ResponseStoreDto>());
        }

        var ret = res.Select(s => new ResponseStoreDto
        {
            Id = s.Id,
            Description = s.Description,
            Address = s.Address,
            IsActive = s.IsActive,
            FeaturedImage = s.FeaturedImage,
            StoreEmail = s.Email,
            Logo = s.Logo,
            StoreName = s.StoreName,
            StorePhoneNumber = s.PhoneNumber,
            WorkingHoursStart = s.WorkingHoursStart,
            WorkingHoursEnd = s.WorkingHoursEnd
        }).ToList();

        return Result<List<ResponseStoreDto>>.Success(ret);

    }
}
