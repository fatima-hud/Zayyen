using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Users.Commands.DeleteAccount;

public class DeleteAccountCommandHandler : IRequestHandler<DeleteAccountCommand, Result>
{
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUserService _currentUserService;

    public DeleteAccountCommandHandler(
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        IUserRepository userRepository,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _storeRepository = storeRepository;
        _userRepository = userRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
    {
     
        

        var user = await _userManager.FindByIdAsync(request.UserId);
        if (user == null)
        {
            return Result.NotFound("المستخدم غير موجود");
        }
        user.IsDeleted = true;
        user.IsBanned = false;
        user.UserName = $"{user.UserName}_Deleted_{Guid.NewGuid()}";
        user.Email = $"{Guid.NewGuid()}_{user.Email}";
        var stores = await _storeRepository.GetAllStoresByAdminAsync(request.UserId, cancellationToken);
        foreach (var store in stores)
        {
            store.IsActive = false;
            await _storeRepository.UpdateAsync(store, cancellationToken);
        }
        await _userManager.UpdateAsync(user);
        await _userRepository.SaveChangesAsync();
        return Result.Success();

    }
}
