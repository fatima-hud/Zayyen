using Zayyen.Application.Dto.DeliverySettings;

namespace Zayyen.Application.Checkouts.Queries.EstimateDeliveryFeeQuery;

public sealed record EstimateDeliveryFeeQuery : IRequest<Result<DeliveryFeeResponseDto>>

{
    public double CustomerLat { get; set; }

    public double CustomerLng { get; set; }
}