using Microsoft.Extensions.Caching.Memory;
using Zayyen.Application.Dto.DeliverySettingsDto;
using Zayyen.Core.Entity;

namespace Zayyen.Application.DeliverySettings.Commands.Update;

public class UpdateDeliverySettingsCommand : IRequest<Result<DeliverySettingsDto>>
{
    public decimal MinimumFee { get; set; }
    public decimal BaseFee { get; set; }
    public decimal PricePerKm { get; set; }
    public decimal ExtraStoreFee { get; set; }
    public double RoadFactor { get; set; }
    public double MaxDistanceKm { get; set; }
}
