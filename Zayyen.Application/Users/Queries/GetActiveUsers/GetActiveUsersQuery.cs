using Zayyen.Application.Dto.User;

namespace Zayyen.Application.Users.Queries.GetActiveUsers;

public class GetActiveUsersQuery : IRequest<Result<List<ResponseGetActiveUserDto>>>
{
}
