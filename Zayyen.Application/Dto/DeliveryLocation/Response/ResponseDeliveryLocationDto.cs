using System;

namespace Zayyen.Application.Dto.DeliveryLocation.Response
{
    public class ResponseDeliveryLocationDto
    {
        public int Id { get; set; }

        public int DeliveryId { get; set; }

        public double Latitude { get; set; }

        public double Longitude { get; set; }

        public DateTime TimeStamp { get; set; }
    }
}