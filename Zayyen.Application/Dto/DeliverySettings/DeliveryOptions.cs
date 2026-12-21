namespace Zayyen.Application.Dto.DeliverySettings
{
    public class DeliveryOptions
    {
        public decimal MinimumFee { get; set; }

        public decimal BaseFee { get; set; }

        public decimal PricePerKm { get; set; }

        public decimal ExtraStoreFee { get; set; }

        public double RoadFactor { get; set; } = 1.3;

        public double MaxDistanceKm { get; set; } = 60;
    }
}