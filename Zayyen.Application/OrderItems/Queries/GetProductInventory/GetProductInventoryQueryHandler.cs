using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Dto.ProductInventory;

namespace Zayyen.Application.OrderItems.Queries.GetProductInventory;

public class GetProductInventoryQueryHandler : IRequestHandler<GetProductInventoryQuery, Result<List<ResponseGetOrderDetailesDto>>>
{
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetProductInventoryQueryHandler(
        IOrderItemRepository orderItemRepository,
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        ICurrentUserService currentUserService)
    {
        _orderItemRepository = orderItemRepository;
        _userManager = userManager;
        _storeRepository = storeRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<List<ResponseGetOrderDetailesDto>>> Handle(GetProductInventoryQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<List<ResponseGetOrderDetailesDto>>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<List<ResponseGetOrderDetailesDto>>.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<List<ResponseGetOrderDetailesDto>>.BadRequest("مستخدم محظور");
        }

        var store = await _storeRepository.GetStoreByAdminAsync(userId,request.StoreId,cancellationToken);
        if (store == null)
        {
            return Result<List<ResponseGetOrderDetailesDto>>.NotFound("المتجر غير موجود");
        }

        if (!request.StartDate.HasValue || !request.EndDate.HasValue)
        {
            return Result<List<ResponseGetOrderDetailesDto>>
                .BadRequest("تاريخ غير صالح");
        }

        if (request.StartDate > request.EndDate)
        {
            return Result<List<ResponseGetOrderDetailesDto>>.BadRequest("يجب ان يكون تاريخ بداية الجرد اصغر من تاريخ النهاية");
        }

        var res = await _orderItemRepository.GetProductInventoryAsync(store.Id, request.StartDate.Value, request.EndDate.Value);
        if (res == null)
        {
            return Result<List<ResponseGetOrderDetailesDto>>.NotFound("لا يوجد مبيعات في هذا المتجر خلال الفترة المحددة");
        }

        return Result<List<ResponseGetOrderDetailesDto>>.Success(res);

    }
}
