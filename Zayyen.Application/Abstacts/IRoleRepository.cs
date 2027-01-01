using Zayyen.Application.Dto.Role.Response;
using Zayyen.Infrastructure.InfrastructureBases;
namespace Zayyen.Application.Abstacts
{
    public interface IRoleRepository : IGenericRepositoryAsync<IdentityRole>
    {
        Task<string?> GetRoleIdByName(string roleName);
        Task<List<ResponseGetRolesByUserDto>> GetRolesByUserAsync(string userId);
    }
}
