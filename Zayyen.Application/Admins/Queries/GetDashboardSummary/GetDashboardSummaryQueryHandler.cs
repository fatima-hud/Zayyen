using Zayyen.Application.Dto.Admin.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Admins.Queries.GetDashboardSummary;

public class GetDashboardSummaryQueryHandler : IRequestHandler<GetDashboardSummaryQuery, Result<ResponseDashboardSummaryDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetDashboardSummaryQueryHandler(
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        IProductRepository productRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _storeRepository = storeRepository;
        _productRepository = productRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseDashboardSummaryDto>> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseDashboardSummaryDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var admin = await _userManager.FindByIdAsync(userId);
        if (admin == null || admin.IsDeleted)
            return Result<ResponseDashboardSummaryDto>.NotFound("الادمن غير موجود");

        var store = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId, cancellationToken);
        if (store == null)
            return Result<ResponseDashboardSummaryDto>.NotFound("المتجر غير موجود");

        var ret = await _productRepository.GetDashboardSummaryAsync(store.Id);
        return Result<ResponseDashboardSummaryDto>.Success(ret);
    }
}
