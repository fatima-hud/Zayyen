using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.DeliverySettings;
using Zayyen.Application.Dto.DeliverySettingsDto;
using Zayyen.Core.Entity;

namespace Zayyen.Application.Services.DeliverySettings
{
    public class DeliverySettingsService : IDeliverySettingsService
    {
        private const string CacheKey = "delivery-settings";
        private readonly ISuperAdminRepository _superAdminRepository;
        private readonly IMemoryCache _cache;
        private readonly IDeliverySettingRepository _deliverySettingRepository;

        public DeliverySettingsService(
            ISuperAdminRepository superAdminRepository,
            IMemoryCache cache,
            IDeliverySettingRepository deliverySettingRepository)
        {
            _superAdminRepository = superAdminRepository;
            _cache = cache;
            _deliverySettingRepository = deliverySettingRepository;
        }

        // قيم افتراضية إذا الصف مش موجود (احتياط)
        private static DeliverySetting Defaults() => new()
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

        private static DeliverySettingsDto ToDto(DeliverySetting s) => new()
        {
            MinimumFee = s.MinimumFee,
            BaseFee = s.BaseFee,
            PricePerKm = s.PricePerKm,
            ExtraStoreFee = s.ExtraStoreFee,
            RoadFactor = s.RoadFactor,
            MaxDistanceKm = s.MaxDistanceKm,
            UpdatedAt = s.UpdatedAt
        };

        public async Task<DeliveryOptions> GetOptionsAsync()
        {
            if (_cache.TryGetValue(CacheKey, out DeliveryOptions? cached) && cached != null)
                return cached;

            var s = await _superAdminRepository.GetDeliverySettingsAsync();
            if (s == null)
                s = Defaults();

            var options = new DeliveryOptions
            {
                MinimumFee = s.MinimumFee,
                BaseFee = s.BaseFee,
                PricePerKm = s.PricePerKm,
                ExtraStoreFee = s.ExtraStoreFee,
                RoadFactor = s.RoadFactor,
                MaxDistanceKm = s.MaxDistanceKm
            };

            _cache.Set(CacheKey, options, TimeSpan.FromMinutes(1));
            return options;
        }

        public async Task<DeliverySettingsDto> GetAsync()
        {
            var s = await _superAdminRepository.GetDeliverySettingsAsync();
            if (s == null)
                s = Defaults();

            return ToDto(s);
        }

        public async Task<(bool Ok, string? Error, DeliverySettingsDto? Data)> UpdateAsync(UpdateDeliverySettingsDto dto, CancellationToken cancellationToken )
        {
            const decimal MaxMoney = 10_000_0m;

            if (dto.MinimumFee < 0 || dto.BaseFee < 0 || dto.PricePerKm < 0 || dto.ExtraStoreFee < 0)
                return (false, "الأسعار لازم تكون صفر أو أكتر", null);

            if (dto.MinimumFee > MaxMoney || dto.BaseFee > MaxMoney ||
                dto.PricePerKm > MaxMoney || dto.ExtraStoreFee > MaxMoney)
                return (false, "قيمة السعر كبيرة بشكل غير منطقي", null);

            if (dto.RoadFactor < 1 || dto.RoadFactor > 3)
                return (false, "معامل الطريق لازم يكون بين 1 و 3", null);

            if (dto.MaxDistanceKm < 1 || dto.MaxDistanceKm > 500)
                return (false, "أقصى مسافة لازم تكون بين 1 و 500 كم", null);

            var s = await _superAdminRepository.GetDeliverySettingsAsync();
            if (s == null)
            {
                s = new DeliverySetting
                {
                    Id = 1
                };
                await _deliverySettingRepository.AddAsync(s,cancellationToken);
            }

            s.MinimumFee = dto.MinimumFee;
            s.BaseFee = dto.BaseFee;
            s.PricePerKm = dto.PricePerKm;
            s.ExtraStoreFee = dto.ExtraStoreFee;
            s.RoadFactor = dto.RoadFactor;
            s.MaxDistanceKm = dto.MaxDistanceKm;
            s.UpdatedAt = DateTime.UtcNow;

            await _deliverySettingRepository.SaveChangesAsync();
            _cache.Remove(CacheKey);
            // التعديل بينطبق فوراً
            return (true, null, ToDto(s));
        }
    }
}