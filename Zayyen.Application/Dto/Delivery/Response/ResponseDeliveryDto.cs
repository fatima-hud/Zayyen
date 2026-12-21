using Zayyen.Core.Enums;

namespace Zayyen.Application.Dto.Delivery.Response
{
    public class ResponseDeliveryDto
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string DriverId { get; set; } = string.Empty;

        public string DriverName { get; set; } = string.Empty;

        public string DriverPhoneNumber { get; set; } = string.Empty;

        public DateTime StartTime { get; set; }

        public DateTime? EndTime { get; set; }

        public string AddressLocation { get; set; } = string.Empty;

        public enDeliveryStatus Status { get; set; }
    }
}