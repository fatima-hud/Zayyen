namespace Zayyen.Application.Auths.Commands.ConfirmEmail
{
    public class ConfirmEmailCommand : IRequest<Result>
    {

        public string Email { get; set; } = string.Empty;

        public string Code { get; set; } = string.Empty;
    }
}
