namespace Zayyen.Application.SuperAdmins.Commands.RemoveRole
{
    public class RemoveRoleCommand : IRequest<Result>
    {

        public string UserId { get; set; } = null!;

        public string Role { get; set; } = string.Empty;
    }
}
