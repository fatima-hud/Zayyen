namespace Zayyen.Application.Dto.DeliverySettings
{
    public class DeliveryFeeResponseDto
    {
        public decimal Fee { get; set; }

        public double TripKm { get; set; }

        public int StoresCount { get; set; }

        public bool Deliverable { get; set; } = true;

        public string? Message { get; set; }

        public List<int> MissingLocationStoreIds { get; set; } = new();

        public decimal SeparateFee { get; set; }

        public decimal Savings { get; set; }
    }
}