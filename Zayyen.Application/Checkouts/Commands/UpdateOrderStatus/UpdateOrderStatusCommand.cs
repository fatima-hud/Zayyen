using Zayyen.Application.Dto.Order.Response;

namespace Zayyen.Application.Checkouts.Commands.UpdateOrderStatus
{
    public sealed record UpdateOrderStatusCommand : IRequest<Result<ResponseAddOrderDto>>

    {
        public int OrderId { get; set; }
        public enOrderStatus Status { get; set; }

        public string? CancelReason { get; set; }

    }
}