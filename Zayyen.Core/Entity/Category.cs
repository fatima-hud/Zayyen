
namespace Zayyen.Core.Entity
{
    public class Category
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAt { get; set; }

        public IEnumerable<Product> Products { get; set; } = new List<Product>();

        public ICollection<StoreCategory> StoreCategories { get; set; } = new List<StoreCategory>();
    }
}
