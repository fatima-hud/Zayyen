namespace Zayyen.Application.Dto.DeliverySettings
{
    public class UpdateDeliverySettingsDto
    {
        public decimal MinimumFee { get; set; }

        public decimal BaseFee { get; set; }

        public decimal PricePerKm { get; set; }

        public decimal ExtraStoreFee { get; set; }

        public double RoadFactor { get; set; }

        public double MaxDistanceKm { get; set; }
    }
}