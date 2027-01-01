using Zayyen.Application.Dto.Store.Response;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Stores.Commands.UpdateStore
{
    public class UpdateStoreCommandHandler
        : IRequestHandler<UpdateStoreCommand, Result<ResponseStoreDto>>
    {
        private readonly IStoreRepository _storeRepository;
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly UserManager<User> _userManager;

        public UpdateStoreCommandHandler(IStoreRepository storeRepository, IUserRepository userRepository, ICurrentUserService currentUserService, UserManager<User> userManager)
        {
            _storeRepository = storeRepository;
            _userRepository = userRepository;
            _currentUserService = currentUserService;
            _userManager = userManager;
        }

        public async Task<Result<ResponseStoreDto>> Handle(
            UpdateStoreCommand request,
            CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return Result<ResponseStoreDto>.UnAuthorized("غير مصرح لك");
            }


            await using var trans = await _storeRepository.BeginTransactionAsync();

            try
            {
                var user = await _userManager.FindByIdAsync(userId);

                if (user == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseStoreDto>.NotFound("مستخدم غير موجود");
                }

                var store = await _storeRepository.GetByIdAsync(
                    request.StoreId,
                    cancellationToken);

                if (store == null)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseStoreDto>.NotFound("متجر غير موجود");
                }

                if (store.IsDeleted)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseStoreDto>.BadRequest("متجر محذوف مسبقا");
                }

                if (!store.IsActive)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseStoreDto>.BadRequest("متجر غير نشط");
                }

                if (store.StoreStatus != enStoreStatus.Approved)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseStoreDto>.BadRequest(
                        $"حالة المتجر غير مناسبة للتعديل: {store.StoreStatus}");
                }

                if (userId != store.OwnerId)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseStoreDto>.BadRequest("غير مصرح لك تعديل المتجر");
                }

                // Update Store Name
                if (!string.IsNullOrWhiteSpace(request.StoreName))
                {
                    var storeName = request.StoreName.Trim();

                    var isStoreNameExist = await _storeRepository
                        .IsNameExistAsync(storeName, request.StoreId);

                    if (isStoreNameExist)
                    {
                        await trans.RollbackAsync();
                        return Result<ResponseStoreDto>.BadRequest(
                            "اسم المتجر مستخدم مسبقا");
                    }

                    store.StoreName = storeName;
                }

                // Update Description
                if (!string.IsNullOrWhiteSpace(request.Description))
                {
                    store.Description = request.Description.Trim();
                }

                // Update Address
                if (!string.IsNullOrWhiteSpace(request.Address))
                {
                    store.Address = request.Address.Trim();
                }

                // Update Working Hours
                var start = request.WorkingHoursStart ?? store.WorkingHoursStart;
                var end = request.WorkingHoursEnd ?? store.WorkingHoursEnd;

                if (end <= start)
                {
                    await trans.RollbackAsync();
                    return Result<ResponseStoreDto>.BadRequest(
                        "انتهاء ساعات العمل يجب أن يكون أكبر من بداية ساعات العمل");
                }

                store.WorkingHoursStart = start;
                store.WorkingHoursEnd = end;

                // Update Phone Number
                if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
                {
                    var phoneNumber = request.PhoneNumber.Trim();

                    var isPhoneNumberExist = await _storeRepository
                        .IsPhoneNumberExistAsync(phoneNumber);

                    if (isPhoneNumberExist)
                    {
                        await trans.RollbackAsync();
                        return Result<ResponseStoreDto>.BadRequest(
                            "رقم الهاتف موجود مسبقا");
                    }

                    var existingUser = await _userRepository
                        .GetUserByPhoneNumberAsync(phoneNumber);

                    if (existingUser != null && existingUser.Id != store.OwnerId)
                    {
                        await trans.RollbackAsync();
                        return Result<ResponseStoreDto>.BadRequest(
                            "رقم الهاتف موجود مسبقا");
                    }

                    store.PhoneNumber = phoneNumber;
                }

                await _storeRepository.UpdateAsync(store, cancellationToken);

                await trans.CommitAsync();

                var response = new ResponseStoreDto
                {
                    Id = store.Id,
                    StoreName = store.StoreName,
                    StorePhoneNumber = store.PhoneNumber,
                    Address = store.Address,
                    Description = store.Description,
                    StoreEmail = store.Email,
                    Logo = store.Logo,
                    FeaturedImage = store.FeaturedImage,
                    WorkingHoursStart = store.WorkingHoursStart,
                    WorkingHoursEnd = store.WorkingHoursEnd,
                    IsActive = store.IsActive
                };

                return Result<ResponseStoreDto>.Success(response);
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();

                // Log exception using ILogger in production

                return Result<ResponseStoreDto>.Failure(
                    "حدث خطأ داخلي أثناء تعديل المتجر");
            }
        }
    }
}
