namespace Zayyen.Application.SuperAdmins.Commands.AddRole
{
    public class AddRoleCommand : IRequest<Result>
    {
     

        public string UserId { get; set; } = null!;

        public string Role { get; set; } = string.Empty;

    }
}
