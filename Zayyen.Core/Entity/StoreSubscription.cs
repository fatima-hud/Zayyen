

namespace Zayyen.Core.Entity
{
    public class StoreSubscription
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public enPlanKey Plan { get; set; }
        public enSubscriptionKind Kind { get; set; }
        public DateTime? EndsAt { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}