using Zayyen.Application.Dto.RequestStore.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.StoreRequests.Commands.UpdateStoreRequest;

public class UpdateStoreRequestCommandHandler : IRequestHandler<UpdateStoreRequestCommand, Result<ResponseUpdateRequestStoreDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly ICurrentUserService _currentUserService;

    public UpdateStoreRequestCommandHandler(
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _storeRepository = storeRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseUpdateRequestStoreDto>> Handle(UpdateStoreRequestCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseUpdateRequestStoreDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<ResponseUpdateRequestStoreDto>.NotFound("User not found");
        }
        if (user.IsBanned)
        {
            return Result<ResponseUpdateRequestStoreDto>.BadRequest("User is banned");
        }
        var store = await _storeRepository.GetByIdAsync(request.StoreId, cancellationToken);
        if (store == null)
        {
            return Result<ResponseUpdateRequestStoreDto>.NotFound("Store not found");
        }
        if (store.OwnerId != userId)
        {
            return Result<ResponseUpdateRequestStoreDto>.BadRequest("You are not owner this store");
        }
        if (store.StoreStatus != enStoreStatus.Pending)
        {
            return Result<ResponseUpdateRequestStoreDto>.BadRequest("You can't update this request");
        }
        var trans = await _storeRepository.BeginTransactionAsync();
        try
        {
            if (!string.IsNullOrWhiteSpace(request.StoreName))
            {
                var isStoreNameExist = await _storeRepository.IsNameExistAsync(request.StoreName, request.StoreId);
                if (isStoreNameExist)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseUpdateRequestStoreDto>.BadRequest("This store name is already exist");
                }
                store.StoreName = request.StoreName;
            }
            if (!string.IsNullOrWhiteSpace(request.Description))
            {
                store.Description = request.Description;
            }
            if (!string.IsNullOrWhiteSpace(request.Address))
            {
                store.Address = request.Address;
            }
            /*if (request.Latitude.HasValue)
            {
                if (request.Latitude < -90 || request.Latitude > 90)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseUpdateRequestStoreDto>.BadRequest("Invalid latitude");
                }
                store.Latitude = request.Latitude.Value;
            }
            if (request.Longitude.HasValue)
            {
                if (request.Longitude < -180 || request.Longitude > 180)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseUpdateRequestStoreDto>.BadRequest("Invalid longitude");
                }
                store.Longitude = request.Longitude.Value;
            }*/
            var start = request.WorkingHoursStart ?? store.WorkingHoursStart;
            var end = request.WorkingHoursEnd ?? store.WorkingHoursEnd;
            var isInvalidRange = start < TimeSpan.Zero || end < TimeSpan.Zero || start >= TimeSpan.FromHours(24) || end >= TimeSpan.FromHours(24);
            if (isInvalidRange)
            {
                await trans.RollbackAsync();
                return Result<ResponseUpdateRequestStoreDto>.BadRequest("Invalid working hours");
            }
            if (end <= start)
            {
                await trans.RollbackAsync();
                return Result<ResponseUpdateRequestStoreDto>.BadRequest("Invalid Working hours");
            }
            store.WorkingHoursStart = start;
            store.WorkingHoursEnd = end;
            await _storeRepository.UpdateAsync(store,cancellationToken);
            await trans.CommitAsync(cancellationToken);
            var ret = new ResponseUpdateRequestStoreDto
            {
                StoreId = store.Id,
                StoreName = store.StoreName,
                Description = store.Description,
                Address = store.Address,
                //Latitude = store.Latitude,
                //Longitude = store.Longitude,
                WorkingHoursStart = store.WorkingHoursStart,
                WorkingHoursEnd = store.WorkingHoursEnd
            };
            return Result<ResponseUpdateRequestStoreDto>.Success(ret);
        }
        catch (Exception ex)
        {
            await trans.RollbackAsync();
            return Result<ResponseUpdateRequestStoreDto>.BadRequest($"Error: {ex.Message}");
        }

    }
}
