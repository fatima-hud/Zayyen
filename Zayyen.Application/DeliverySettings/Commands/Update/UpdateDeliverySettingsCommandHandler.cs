using Microsoft.Extensions.Caching.Memory;
using Zayyen.Application.Dto.DeliverySettingsDto;
using Zayyen.Core.Entity;

namespace Zayyen.Application.DeliverySettings.Commands.Update;

public class UpdateDeliverySettingsCommandHandler : IRequestHandler<UpdateDeliverySettingsCommand, Result<DeliverySettingsDto>>
{
    private readonly ISuperAdminRepository _superAdminRepository;
    private readonly IDeliverySettingRepository _deliverySettingRepository;
    private readonly IMemoryCache _cache;

    public UpdateDeliverySettingsCommandHandler(
        ISuperAdminRepository superAdminRepository,
        IDeliverySettingRepository deliverySettingRepository,
        IMemoryCache cache)
    {
        _superAdminRepository = superAdminRepository;
        _deliverySettingRepository = deliverySettingRepository;
        _cache = cache;
    }

    public async Task<Result<DeliverySettingsDto>> Handle(UpdateDeliverySettingsCommand request, CancellationToken cancellationToken)
    {
        var s = await _superAdminRepository.GetDeliverySettingsAsync();
        if (s == null)
        {
            s = new DeliverySetting
            {
                Id = 1
            };
            await _deliverySettingRepository.AddAsync(s, cancellationToken);
        }

        s.MinimumFee = request.MinimumFee;
        s.BaseFee = request.BaseFee;
        s.PricePerKm = request.PricePerKm;
        s.ExtraStoreFee = request.ExtraStoreFee;
        s.RoadFactor = request.RoadFactor;
        s.MaxDistanceKm = request.MaxDistanceKm;
        s.UpdatedAt = DateTime.UtcNow;
        
        await _deliverySettingRepository.UpdateAsync(s, cancellationToken);
      
        _cache.Remove(DeliverySettingsMapping.CacheKey);

        return Result<DeliverySettingsDto>.Success(DeliverySettingsMapping.ToDto(s));
    }
}
