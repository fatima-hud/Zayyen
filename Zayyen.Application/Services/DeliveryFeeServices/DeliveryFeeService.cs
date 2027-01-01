using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Zayyen.Application.Abstacts;
using Zayyen.Application.Dto.DeliverySettings;
using Zayyen.Application.Services.DeliverySettings;
using Zayyen.Core.Helping;
using Zayyen.Core.Results;

namespace Zayyen.Application.Services.DeliveryFeeServices
{
    public class DeliveryFeeService : IDeliveryFeeService
    {
        private readonly IDeliverySettingsService _settings;
        private readonly IStoreRepository _storeRepository;

        public DeliveryFeeService(IStoreRepository storeRepository, IDeliverySettingsService settings)
        {
            _storeRepository = storeRepository;
            _settings = settings;
        }

        public async Task<Result<DeliveryFeeResponseDto>> EstimateAsync(DeliveryFeeRequestDto dto,CancellationToken cancellationToken)
        {
            if (dto == null || dto.StoreIds == null || !dto.StoreIds.Any())
                return Result<DeliveryFeeResponseDto>.BadRequest("السلة فاضية");

            if (dto.CustomerLat < -90 || dto.CustomerLat > 90 ||
                dto.CustomerLng < -180 || dto.CustomerLng > 180)
                return Result<DeliveryFeeResponseDto>.BadRequest("موقع غير صالح");

            var ids = dto.StoreIds.Distinct().ToList();
            if (ids.Count == 0)
                return Result<DeliveryFeeResponseDto>.BadRequest("السلة فاضية");

            var options = await _settings.GetOptionsAsync();

            // نمط الرسم الثابت: سعر الكم = 0، فما بنحتاج مواقع المتاجر
            if (options.PricePerKm == 0)
            {
                var response = new DeliveryFeeResponseDto
                {
                    Fee = DeliveryFeeCalculator.Fee(0, ids.Count, options),
                    TripKm = 0,
                    StoresCount = ids.Count
                };
                return Result<DeliveryFeeResponseDto>.Success(response);
            }

            var stores = await _storeRepository.GetStoreLocationAsync(ids);
            if (stores == null || stores.Count == 0)
                return Result<DeliveryFeeResponseDto>.BadRequest("المتاجر غير موجودة");

            var missing = ids
                .Except(stores.Where(s => s.Latitude.HasValue && s.Longitude.HasValue).Select(s => s.Id))
                .ToList();

            if (missing.Count > 0)
                return Result<DeliveryFeeResponseDto>.BadRequest("بعض المتاجر ما حددت موقعها بعد");

            var customer = new GeoPoint(dto.CustomerLat, dto.CustomerLng);
            var points = stores.Select(s => new GeoPoint(s.Latitude!.Value, s.Longitude!.Value)).ToList();
            var tripKm = DeliveryFeeCalculator.TripKm(points, customer) * options.RoadFactor;

            if (tripKm > options.MaxDistanceKm)
                return Result<DeliveryFeeResponseDto>.BadRequest("الموقع خارج نطاق التوصيل");

            var fee = DeliveryFeeCalculator.Fee(tripKm, ids.Count, options);

            // لو كل متجر بتوصيلة لحاله
            decimal separate = 0;
            foreach (var p in points)
            {
                var km = DeliveryFeeCalculator.TripKm(new List<GeoPoint> { p }, customer) * options.RoadFactor;
                separate += DeliveryFeeCalculator.Fee(km, 1, options);
            }

            var ret = new DeliveryFeeResponseDto
            {
                Fee = fee,
                TripKm = Math.Round(tripKm, 1),
                StoresCount = ids.Count,
                SeparateFee = separate,
                Savings = Math.Max(0, separate - fee)
            };

            return Result<DeliveryFeeResponseDto>.Success(ret);
        }
    }
}