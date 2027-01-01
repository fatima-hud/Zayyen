using Zayyen.Application.Dto.StoreFollower.Response;
using Zayyen.Core.Entity;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.StoreFollowers.Commands.ToggleFollow;

public class ToggleStoreFollowCommandHandler : IRequestHandler<ToggleStoreFollowCommand, Result<ResponseGetStoreFollowerDto>>
{
    private readonly IStoreFollowerRepository _storeFollowerRepository;
    private readonly UserManager<User> _userManager;
    private readonly IStoreRepository _storeRepository;
    private readonly ICurrentUserService _currentUserService;

    public ToggleStoreFollowCommandHandler(
        IStoreFollowerRepository storeFollowerRepository,
        UserManager<User> userManager,
        IStoreRepository storeRepository,
        ICurrentUserService currentUserService)
    {
        _storeFollowerRepository = storeFollowerRepository;
        _userManager = userManager;
        _storeRepository = storeRepository;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseGetStoreFollowerDto>> Handle(ToggleStoreFollowCommand request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseGetStoreFollowerDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result<ResponseGetStoreFollowerDto>.NotFound("المستخدم غير موجود");
        }

        var store = await _storeRepository.GetByIdAsync(request.StoreId,cancellationToken);
        if (store == null)
        {
            return Result<ResponseGetStoreFollowerDto>.NotFound("المتجر غير موجود");
        }

        var storeFollower = await _storeFollowerRepository.GetStoreFollowerByUserAsync(userId, request.StoreId);
        if (storeFollower == null)
        {
            storeFollower = new StoreFollower
            {
                UserId = userId,
                StoreId = request.StoreId,
                IsFollow = true
            };
            await _storeFollowerRepository.AddAsync(storeFollower,cancellationToken);
        }
        else
        {
            storeFollower.IsFollow = !storeFollower.IsFollow;
            await _storeFollowerRepository.SaveChangesAsync();
        }

        var ret = new ResponseGetStoreFollowerDto
        {
            Id = storeFollower.Id,
            StoreId = storeFollower.StoreId,
            IsFollow = storeFollower.IsFollow,
        };

        return Result<ResponseGetStoreFollowerDto>.Success(ret);

    }
}
