namespace Zayyen.Application.SuperAdmins.Commands.RevokeToken
{
    public class RevokeTokenCommand : IRequest<Result<bool>>
    {
        public string UserId { get; set; } = string.Empty;
    }
}
