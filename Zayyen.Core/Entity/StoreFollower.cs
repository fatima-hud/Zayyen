namespace Zayyen.Core.Entity
{
    public class StoreFollower
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public string UserId { get; set; } = null!;
        public User User { get; set; } = null!;
        public bool IsFollow { get; set; }
        public Store Store { get; set; } = null!;

    }
}