namespace Zayyen.Application.Dto.DeliverySettings
{
    public class DeliveryFeeRequestDto
    {
        public double CustomerLat { get; set; }
        public double CustomerLng { get; set; }
        public List<int> StoreIds { get; set; } = new();
    }
}