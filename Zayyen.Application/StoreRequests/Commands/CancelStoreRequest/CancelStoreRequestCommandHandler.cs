using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.StoreRequests.Commands.CancelStoreRequest;

public class CancelStoreRequestCommandHandler : IRequestHandler<CancelStoreRequestCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly ICurrentUserService _currentUserService;

    public CancelStoreRequestCommandHandler(
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _storeRepository = storeRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(CancelStoreRequestCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result.NotFound("مستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result.BadRequest("مستخدم محظور");
        }
        var store = await _storeRepository.GetByIdAsync(request.StoreId, cancellationToken);
        if (store == null)
        {
            return Result.NotFound("الطلب غير موجود");
        }
        if (store.OwnerId != userId)
        {
            return Result.BadRequest("انت لست صاحب هذا الطلب");
        }
        if (store.StoreStatus != enStoreStatus.Pending)
        {
            return Result.BadRequest("لا يمكن الغاء الطلب");
        }
        store.StoreStatus = enStoreStatus.Cancelled;
        store.IsActive = false;
        await _storeRepository.UpdateAsync(store,cancellationToken);
        return Result.Success();

    }
}
