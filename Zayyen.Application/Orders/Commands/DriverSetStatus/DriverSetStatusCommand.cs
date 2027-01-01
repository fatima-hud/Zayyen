using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Orders.Commands.DriverSetStatus;

public class DriverSetStatusCommand : IRequest<Result<bool>>
{
    public int OrderId { get; set; }
    public enOrderStatus NewStatus { get; set; }
}
