using Zayyen.Application.Dto.Role.Response;

namespace Zayyen.Application.SuperAdmins.Queries.GetAllRolesByUser
{
    public class GetAllRolesByUserQuery : IRequest<Result<List<ResponseGetRolesByUserDto>>>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
