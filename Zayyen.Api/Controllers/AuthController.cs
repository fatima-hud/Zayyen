
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Auths.Commands.Add;
using Zayyen.Application.Auths.Commands.ConfirmEmail;
using Zayyen.Application.Auths.Commands.ForgotPassword;
using Zayyen.Application.Auths.Commands.Login;
using Zayyen.Application.Auths.Commands.RefreshToken;
using Zayyen.Application.Auths.Commands.ResendOtpCode;
using Zayyen.Application.Auths.Commands.ResetPassword;
using Zayyen.Application.Dto.Authontication.Response;
using Zayyen.Application.Dto.LogIn.Response;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class AuthController(IMediator mediator) : ControllerBase
    {


        [HttpPost]
        public async Task<ApiResult> Register([FromBody] AddUserCommand request, CancellationToken cancellationToken)
        {

            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Created() : this.ToApiResult(res);

        }

        [HttpPost]
        public async Task<ApiResult<LogInResponse>> Login([FromBody] LoginCommand request, CancellationToken cancellationToken)
        {

            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<LogInResponse>.Ok(res.Value!) : this.ToApiResult(res);
        }


        [HttpPost]
        public async Task<ApiResult> ConfirmEmail([FromBody] ConfirmEmailCommand request, CancellationToken cancellationToken)
        {

            var res = await mediator.Send(request, cancellationToken);

            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);
        }

        [HttpPost]
        public async Task<ApiResult> ResendOtpCode([FromBody] ResendOtpCodeCommand request, CancellationToken cancellationToken)
        {

            var res = await mediator.Send(request, cancellationToken);

            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);

        }


        [HttpPost]
        public async Task<ApiResult<AuthResponse>> RefreshToken([FromBody] RefreshTokenCommand request, CancellationToken cancellationToken)
        {

            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<AuthResponse>.Ok(res.Value!) : this.ToApiResult(res);

        }


        [HttpPost]
        [Authorize]
        public async Task<ApiResult> Logout([FromBody] LogoutCommand request, CancellationToken cancellationToken)
        {

            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);

        }


        [HttpPost]
        public async Task<ApiResult> ForgotPassword([FromBody] ForgetPasswordCommand request, CancellationToken cancellationToken)
        {

            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);


        }
        [HttpPost]
        public async Task<ApiResult> ResetPassword([FromBody] ResetPasswordCommand request,CancellationToken cancellationToken)
        {

            var res = await mediator.Send(request,cancellationToken);
            return res.IsSuccess ? ApiResult.Ok() : this.ToApiResult(res);


        }
    }
}