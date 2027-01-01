using Zayyen.Application.Dto.Admin.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Admins.Queries.GetStoreStats;

public class GetStoreStatsQueryHandler : IRequestHandler<GetStoreStatsQuery, Result<ResponseStoreStatsDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly IStoreStatsRepository _storeStatsRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetStoreStatsQueryHandler(
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        IStoreStatsRepository storeStatsRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _storeRepository = storeRepository;
        _storeStatsRepository = storeStatsRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseStoreStatsDto>> Handle(GetStoreStatsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseStoreStatsDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var admin = await _userManager.FindByIdAsync(userId);
        if (admin == null || admin.IsDeleted)
            return Result<ResponseStoreStatsDto>.NotFound("الادمن غير موجود");

        var store = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId, cancellationToken);
        if (store == null)
            return Result<ResponseStoreStatsDto>.NotFound("المتجر غير موجود");

        var ret = await _storeStatsRepository.GetStoreStatsAsync(store.Id);
        return Result<ResponseStoreStatsDto>.Success(ret);
    }
}
