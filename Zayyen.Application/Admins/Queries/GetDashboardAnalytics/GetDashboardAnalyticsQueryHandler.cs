using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Dto.Admin.Response;

namespace Zayyen.Application.Admins.Queries.GetDashboardAnalytics;

public class GetDashboardAnalyticsQueryHandler : IRequestHandler<GetDashboardAnalyticsQuery, Result<ResponseDashboardAnalyticsDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetDashboardAnalyticsQueryHandler(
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

    public async Task<Result<ResponseDashboardAnalyticsDto>> Handle(GetDashboardAnalyticsQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseDashboardAnalyticsDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var admin = await _userManager.FindByIdAsync(userId);
        if (admin == null || admin.IsDeleted)
            return Result<ResponseDashboardAnalyticsDto>.NotFound("الادمن غير موجود");

        var store = await _storeRepository.GetStoreByAdminAsync(userId, request.StoreId, cancellationToken);
        if (store == null)
            return Result<ResponseDashboardAnalyticsDto>.NotFound("المتجر غير موجود");

        var fromDate = request.FromDate ?? DateTime.UtcNow.AddMonths(-1);
        var endDate = request.EndDate ?? DateTime.UtcNow;

        var ret = await _productRepository.GetDashboardAnalyticsAsync(store.Id, fromDate, endDate);
        return Result<ResponseDashboardAnalyticsDto>.Success(ret);
    }
}
