using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.Message.Request;
using Zayyen.Application.Dto.Message.Response;
using Zayyen.Application.Messages.Commands.MarkAsRead;
using Zayyen.Application.Messages.Commands.Remove;
using Zayyen.Application.Messages.Commands.Send;
using Zayyen.Application.Messages.Commands.Update;
using Zayyen.Application.Services.CurrentUserService;
using Zayyen.Core.Entity;

namespace Zayyen.Hubs
{
    [Authorize]
    public class ChatHub(
        IMediator mediator,
        ICurrentUserService currentUser,
        IComplaintRepository complaintRepository,
        ILogger<ChatHub> logger) : Hub
    {
        public async Task SendMessageAsync(RequestAddMessageDto request)
        {
            SetCurrentUser();
            await GetAuthorizedComplaintAsync(request.ComplaintId);

            var res = await mediator.Send(new SendMessageCommand
            {
                ComplaintId = request.ComplaintId,
                MessageText = request.MessageText
            }, Context.ConnectionAborted);

            if (!res.IsSuccess) throw new HubException(res.Message);

            var saved = res.Value!;
            await Clients.Group(GroupName(request.ComplaintId)).SendAsync("ReceiveMessage", new ResponseGetMessageDto
            {
                Id = saved.Id,
                SenderId = saved.SenderId,
                SenderName = saved.SenderName,
                SenderImageUrl = saved.SenderImageUrl,
                MessageText = saved.MessageText,
                SentAt = saved.SentAt,
                IsRead = saved.IsRead
            });
        }

        public async Task EditMessageAsync(RequestUpdateMessageDto request)
        {
            SetCurrentUser();
            await GetAuthorizedComplaintAsync(request.ComplaintId);

            var res = await mediator.Send(new UpdateMessageCommand
            {
                ComplaintId = request.ComplaintId,
                MessageId = request.MessageId,
                MessageText = request.MessageText
            }, Context.ConnectionAborted);

            if (!res.IsSuccess) throw new HubException(res.Message);

            await Clients.Group(GroupName(request.ComplaintId)).SendAsync("MessageEdited", res.Value);
        }

        public async Task DeleteMessageAsync(RequestRemoveMessageDto request)
        {
            SetCurrentUser();
            await GetAuthorizedComplaintAsync(request.ComplaintId);

            var res = await mediator.Send(new RemoveMessageCommand
            {
                ComplaintId = request.ComplaintId,
                MessageId = request.MessageId
            }, Context.ConnectionAborted);

            if (!res.IsSuccess) throw new HubException(res.Message);

            await Clients.Group(GroupName(request.ComplaintId)).SendAsync("MessageDeleted", res.Value);
        }

        public async Task MarkMessagesAsRead(RequestUpdateReadMessageDto request)
        {
            try
            {
                var userId = SetCurrentUser();
                await GetAuthorizedComplaintAsync(request.ComplaintId);

                var res = await mediator.Send(new MarkMessagesAsReadCommand
                {
                    ComplaintId = request.ComplaintId
                }, Context.ConnectionAborted);

                if (!res.IsSuccess) throw new HubException(res.Message);

                await Clients.Group(GroupName(request.ComplaintId)).SendAsync("MessagesMarkedAsRead", new
                {
                    complaintId = request.ComplaintId,
                    readBy = userId
                });
            }
            catch (Exception ex) when (ex is not HubException)
            {
                logger.LogError(ex, "Error marking messages as read. ComplaintId: {ComplaintId}", request.ComplaintId);
                throw new HubException("حدث خطا داخلي");
            }
        }

        public async Task JoinComplaintGroup(int complaintId)
        {
            SetCurrentUser();
            await GetAuthorizedComplaintAsync(complaintId);
            await Groups.AddToGroupAsync(Context.ConnectionId, GroupName(complaintId));
        }

        private static string GroupName(int complaintId) => $"complaint-{complaintId}";

        private string SetCurrentUser()
        {
            var userId = Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
                throw new HubException("المستخدم غير مصرح له.");

            currentUser.SetUserId(userId);
            return userId;
        }

        private async Task<Complaint> GetAuthorizedComplaintAsync(int complaintId)
        {
            var complaint = await complaintRepository.GetByIdAsync(complaintId, Context.ConnectionAborted)
                ?? throw new HubException("الشكوى غير موجودة.");

            if (complaint.CustomerId != currentUser.UserId && complaint.StoreOwnerId != currentUser.UserId)
                throw new HubException("ليس لديك صلاحية للدخول إلى هذه المحادثة.");

            return complaint;
        }
        public Task LeaveComplaintGroup(int complaintId)
    => Groups.RemoveFromGroupAsync(Context.ConnectionId, $"complaint-{complaintId}");
    }
}