using Zayyen.Application.Services.CurrentUserService;

namespace Zayyen.Application.Orders.Commands.UpdateDriverLocation;

public class UpdateDriverLocationCommand : IRequest<Result<bool>>
{
    public int OrderId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
