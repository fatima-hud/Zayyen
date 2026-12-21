using MediatR;
using Zayyen.Application.Dto.LogIn.Response;
using Zayyen.Core.Results;

namespace Zayyen.Application.Auths.Commands.Login
{
    public class LoginCommand : IRequest<Result<LogInResponse>>
    {

        public string Email { get; init; } = null!;
        public string Password { get; init; } = null!;

    }
}
