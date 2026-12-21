
namespace Zayyen.Core.Entity
{
    public class ExchangeRate
    {
        public int Id { get; set; }

        public decimal UsdToSyp { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
