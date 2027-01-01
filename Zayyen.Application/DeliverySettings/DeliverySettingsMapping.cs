using Zayyen.Application.Dto.DeliverySettingsDto;
using Zayyen.Core.Entity;

namespace Zayyen.Application.DeliverySettings;

public static class DeliverySettingsMapping
{
    // نفس المفتاح المستخدم بـ DeliverySettingsService.GetOptionsAsync
    public const string CacheKey = "delivery-settings";

    // قيم افتراضية إذا الصف مش موجود (احتياط)
    public static DeliverySetting Defaults() => new()
    {
        Id = 1,
        MinimumFee = 200,
        BaseFee = 150,
        PricePerKm = 40,
        ExtraStoreFee = 50,
        RoadFactor = 1.3,
        MaxDistanceKm = 60,
        UpdatedAt = DateTime.UtcNow
    };

    public static DeliverySettingsDto ToDto(DeliverySetting s) => new()
    {
        MinimumFee = s.MinimumFee,
        BaseFee = s.BaseFee,
        PricePerKm = s.PricePerKm,
        ExtraStoreFee = s.ExtraStoreFee,
        RoadFactor = s.RoadFactor,
        MaxDistanceKm = s.MaxDistanceKm,
        UpdatedAt = s.UpdatedAt
    };
}
