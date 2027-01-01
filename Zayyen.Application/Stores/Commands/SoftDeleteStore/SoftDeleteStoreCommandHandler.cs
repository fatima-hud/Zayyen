using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Application.Services.Images;

namespace Zayyen.Application.Stores.Commands.SoftDeleteStore
{
    public class SoftDeleteStoreCommandHandler : IRequestHandler<SoftDeleteStoreCommand, Result>
    {

        private readonly IStoreRepository _storeRepository; 
        private readonly UserManager<User> _userManager;
        private readonly ICurrentUserService _currentUserService;

        public SoftDeleteStoreCommandHandler(IStoreRepository storeRepository, UserManager<User> userManager, ICurrentUserService currentUserService)
        {
            _storeRepository = storeRepository;
            _userManager = userManager;
            _currentUserService = currentUserService;
        }

        public async Task<Result> Handle(SoftDeleteStoreCommand command, CancellationToken cancellationToken)
        {
            var adminId = _currentUserService.UserId;
            var storeId = command.StoreId;
            if(adminId is null)
            {
                return Result.UnAuthorized("user not authorized");
            }
            var trans = await _storeRepository.BeginTransactionAsync();
            try
            {
                var store = await _storeRepository.GetByIdAsync(storeId,cancellationToken);
                if (store == null)
                {
                    await trans.RollbackAsync();
                    return Result.NotFound("متجر غير موجود");
                }
                if (store.IsDeleted)
                {
                    await trans.RollbackAsync();
                    return Result.BadRequest("متجر محذوف مسبقا");
                }

                var currentUser = await _userManager.FindByIdAsync(adminId);
                if (currentUser == null)
                {
                    await trans.RollbackAsync();
                    return Result.NotFound("مالك المتجر غير موجود");
                }

                var isSuperAdmin = await _userManager.IsInRoleAsync(currentUser, "SuperAdmin");
                if (adminId != store.OwnerId && !isSuperAdmin)
                {
                    await trans.RollbackAsync();
                    return Result.BadRequest("غير مصرح لك حذف المتجر");
                }

                var storeOwner = await _userManager.FindByIdAsync(store.OwnerId);
                if (storeOwner == null)
                {
                    await trans.RollbackAsync();
                    return Result.NotFound("مالك المتجر غير موجود");
                }

                if (store.StoreStatus != enStoreStatus.Approved)
                {
                    await trans.RollbackAsync();
                    return Result.NotFound($"المتجر مسبقا {store.StoreStatus}");
                }

                var roleResult = await _userManager.RemoveFromRoleAsync(storeOwner, "Admin");
                if (!roleResult.Succeeded)
                {
                    await trans.RollbackAsync();
                    return Result.BadRequest("فشل في حذف دور الادمن");
                }

                store.IsDeleted = true;
                store.DeletedAt = DateTime.UtcNow;
                store.IsActive = false;
                store.StoreStatus = enStoreStatus.Deleted;
                await _storeRepository.UpdateAsync(store, cancellationToken);
                await trans.CommitAsync();
                return Result.Success("تم حذف المتجر بنجاح");
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync();
                return Result.Failure($"حدث خطا داخلي: {ex.Message}");
            }
        }


    }
}
