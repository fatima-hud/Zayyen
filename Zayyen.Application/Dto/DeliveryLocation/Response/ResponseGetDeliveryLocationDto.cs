namespace Zayyen.Application.Dto.DeliveryLocation.Response
{
    public class ResponseGetDeliveryLocationDto
    {
        public int Id { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public DateTime TimeStamp { get; set; }
    }
}