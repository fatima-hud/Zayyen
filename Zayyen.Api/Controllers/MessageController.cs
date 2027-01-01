using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zayyen.Api.Bases;
using Zayyen.Api.Extension;
using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Messages.Commands.MarkAsRead;
using Zayyen.Application.Messages.Commands.Remove;
using Zayyen.Application.Messages.Commands.Send;
using Zayyen.Application.Messages.Commands.Update;
using Zayyen.Application.Messages.Queries.GetByComplaint;

namespace Zayyen.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class MessageController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        [Authorize]
        public async Task<ApiResult<List<ResponseGetMessageDto>>> GetByComplaint([FromQuery] GetComplaintMessagesQuery request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<List<ResponseGetMessageDto>>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPost]
        [Authorize]
        public async Task<ApiResult<ResponseMessageDto>> Send([FromBody] SendMessageCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseMessageDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult<ResponseUpdateMessageDto>> Update([FromBody] UpdateMessageCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseUpdateMessageDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpDelete]
        [Authorize]
        public async Task<ApiResult<ResponseRemoveMessageDto>> Remove([FromBody] RemoveMessageCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<ResponseRemoveMessageDto>.Ok(res.Value!) : this.ToApiResult(res);
        }

        [HttpPut]
        [Authorize]
        public async Task<ApiResult<int>> MarkAsRead([FromBody] MarkMessagesAsReadCommand request, CancellationToken cancellationToken)
        {
            var res = await mediator.Send(request, cancellationToken);
            return res.IsSuccess ? ApiResult<int>.Ok(res.Value!) : this.ToApiResult(res);
        }
    }
}
