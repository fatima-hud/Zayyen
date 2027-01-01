using Zayyen.Application.Dto.User;

namespace Zayyen.Application.Users.Queries.GetActiveUsers;

public class GetActiveUsersQueryHandler : IRequestHandler<GetActiveUsersQuery, Result<List<ResponseGetActiveUserDto>>>
{
    private readonly IUserRepository _userRepository;

    public GetActiveUsersQueryHandler(
        IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<Result<List<ResponseGetActiveUserDto>>> Handle(GetActiveUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _userRepository.GetActiveUsersAsync();
        if (!users.Any())
        {
            return Result<List<ResponseGetActiveUserDto>>.Success(new List<ResponseGetActiveUserDto>());
        }
        return Result<List<ResponseGetActiveUserDto>>.Success(users);

    }
}
