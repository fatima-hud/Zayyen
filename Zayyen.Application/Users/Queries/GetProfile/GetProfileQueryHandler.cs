using Zayyen.Application.Dto.User;
using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Users.Queries.GetProfile;

public class GetProfileQueryHandler : IRequestHandler<GetProfileQuery, Result<ResponseUserDto>>
{
    private readonly UserManager<User> _userManager;
    private readonly ICurrentUserService _currentUserService;

    public GetProfileQueryHandler(
        UserManager<User> userManager,
        ICurrentUserService currentUserService)
    {
        _userManager = userManager;
        _currentUserService = currentUserService;
    }

    public async Task<Result<ResponseUserDto>> Handle(GetProfileQuery request, CancellationToken cancellationToken)
    {
        var userId = _currentUserService.UserId;
        if (string.IsNullOrEmpty(userId))
            return Result<ResponseUserDto>.UnAuthorized("المستخدم غير مسجل الدخول");

        var user = await _userManager.FindByIdAsync(userId);
        if (user == null || user.IsDeleted)
        {
            return Result<ResponseUserDto>.NotFound("المستخدم غير موجود");
        }
        if (user.IsBanned)
        {
            return Result<ResponseUserDto>.BadRequest("المستخدم محظور");
        }
        var ret = new ResponseUserDto
        {
            Id = userId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            UserName = user.UserName,
            BirthDate = user.BirthDate,
            Email = user.Email,
            Gender = user.Gender,
            PhoneNumber = user.PhoneNumber,
            ProfilePhoto = user.ProfilePhoto
        };
        return Result<ResponseUserDto>.Success(ret);

    }
}
