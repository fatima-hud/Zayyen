using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.User;
using Zayyen.Application.Users.Commands.DeleteAccount;
using Zayyen.Application.Users.Commands.UpdateProfile;
using Zayyen.Application.Users.Commands.UpdateProfilePhoto;
using Zayyen.Application.Users.Queries.GetActiveUsers;
using Zayyen.Application.Users.Queries.GetBannedUsers;
using Zayyen.Application.Users.Queries.GetProfile;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class UserController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<ApiResult<ResponseUserDto>> GetProfile(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetProfileQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseUserDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult<ResponseUserDto>> UpdateProfile([FromBody] UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseUserDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult<string>> UpdateProfilePhoto([FromForm] UpdateProfilePhotoCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<string>.Ok(res.Value!) : this.ToApiResult(res);
        }
      
        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<List<ResponseGetActiveUserDto>>> GetActiveUsers(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetActiveUsersQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetActiveUserDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpGet]
        [Authorize(Roles = "SuperAdmin")]
        public async Task<ApiResult<List<ResponseUserDto>>> GetBannedUsers(CancellationToken cancellationToken)
        {
            var res = await mediator.Send(new GetBannedUsersQuery(), cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseUserDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
