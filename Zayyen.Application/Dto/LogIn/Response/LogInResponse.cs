using Zayyen.Application.Dto.Authontication.Response;
namespace Zayyen.Application.Dto.LogIn.Response
{
    public class LogInResponse
    {
        public List<GetRolesDto> GetRoles { get; set; } = new List<GetRolesDto>();
        public JwtAuthResult JwtAuthResult { get; set; } = new JwtAuthResult();

    }
}
