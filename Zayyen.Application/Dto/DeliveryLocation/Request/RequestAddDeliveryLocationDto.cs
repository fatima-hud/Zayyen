namespace Zayyen.Application.Dto.DeliveryLocation.Request
{
    public class RequestAddDeliveryLocationDto
    {
        public int DeliveryId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }
    }
}