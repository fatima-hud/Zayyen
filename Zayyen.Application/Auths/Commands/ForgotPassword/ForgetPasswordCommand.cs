namespace Zayyen.Application.Auths.Commands.ForgotPassword
{
    public class ForgetPasswordCommand:IRequest<Result>
    {
        public string Email { get; set; } = null!;
    }
}
