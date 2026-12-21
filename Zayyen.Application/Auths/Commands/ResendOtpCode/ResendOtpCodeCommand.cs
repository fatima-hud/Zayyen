namespace Zayyen.Application.Auths.Commands.ResendOtpCode
{
    public class ResendOtpCodeCommand : IRequest<Result>
    {
        public string Email { get; set; } = string.Empty;
    }
}
