namespace Zayyen.Application.SuperAdmins.Commands.UnbanUser
{
    public class UnbanUserCommand : IRequest<Result<bool>>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
