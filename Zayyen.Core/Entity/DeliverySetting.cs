
namespace Zayyen.Core.Entity
{
    public class DeliverySetting
    {
        public int Id { get; set; } 

        public decimal MinimumFee { get; set; } 

        public decimal BaseFee { get; set; } 

        public decimal PricePerKm { get; set; } 

        public decimal ExtraStoreFee { get; set; }  

        public double RoadFactor { get; set; } 

        public double MaxDistanceKm { get; set; } 

        public DateTime UpdatedAt { get; set; }
    }
}
