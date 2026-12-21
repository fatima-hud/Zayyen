namespace Zayyen.Application.Dto.Delivery.Request
{
    public class RequestAddDeliveryDto
    {
        public int OrderId { get; set; }

        public string DriverId { get; set; } = null!;
       
    }
}
