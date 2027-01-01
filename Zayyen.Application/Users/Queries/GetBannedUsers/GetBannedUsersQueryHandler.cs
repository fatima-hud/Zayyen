using Zayyen.Application.Dto.User;

namespace Zayyen.Application.Users.Queries.GetBannedUsers;

public class GetBannedUsersQueryHandler : IRequestHandler<GetBannedUsersQuery, Result<List<ResponseUserDto>>>
{
    private readonly IUserRepository _userRepository;

    public GetBannedUsersQueryHandler(
        IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<List<ResponseUserDto>>> Handle(GetBannedUsersQuery request, CancellationToken cancellationToken)
    {
        var res = await _userRepository.GetBannedUsersAsync();
        if (!res.Any())
        {
            return Result<List<ResponseUserDto>>.Success(new List<ResponseUserDto>());
        }
        var ret = res.Select(u => new ResponseUserDto
        {
            Id = u.Id,
            FirstName = u.FirstName,
            LastName = u.LastName,
            UserName = u.UserName,
            BirthDate = u.BirthDate,
            Email = u.Email,
            Gender = u.Gender,
            PhoneNumber = u.PhoneNumber,
            ProfilePhoto = u.ProfilePhoto
        }).ToList();
        return Result<List<ResponseUserDto>>.Success(ret);

    }
}
