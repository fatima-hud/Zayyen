namespace Zayyen.Core.Entity
{
    public class PlanRequest
    {
        public int Id { get; set; }

        public int StoreId { get; set; }

        public enPlanKey RequestedPlan { get; set; }

        public bool IsHandled { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
