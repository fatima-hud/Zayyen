namespace Zayyen.Core.Entity
{
    public class Order
    {
        public int Id { get; set; }
        public string UserId { get; set; } = null!;
        public User User { get; set; } = null!;
        public string Address { get; set; } = null!;
        public decimal TotalPrice { get; set; }
        public decimal DeliveryFee { get; set; }
        public decimal? FinalTotal { get; set; } 
        public enOrderStatus Status { get; set; }
        public bool IsPickup { get; set; }
        public bool AllReturned { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string? DriverId { get; set; }
        public User? Driver { get; set; }
        public double? DriverLatitude { get; set; }
        public double? DriverLongitude { get; set; }
        public DateTime? DriverLocationUpdatedAt { get; set; }
    }
}