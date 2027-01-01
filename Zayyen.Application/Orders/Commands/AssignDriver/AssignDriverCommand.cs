namespace Zayyen.Application.Orders.Commands.AssignDriver;

public class AssignDriverCommand : IRequest<Result<bool>>
{
    public int OrderId { get; set; }
    public string DriverId { get; set; } = string.Empty;
}
