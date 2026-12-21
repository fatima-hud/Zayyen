namespace Zayyen.Core.Entity
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public int StoreId { get; set; }

        public Store Store { get; set; } = null!;

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;

        public decimal Price { get; set; }

        public decimal PriceAfterDiscount =>
            (DiscountPercentage.HasValue &&
             DiscountStartDate.HasValue &&
             DiscountEndDate.HasValue &&
             DiscountStartDate <= DateTime.UtcNow &&
             DiscountEndDate >= DateTime.UtcNow)
            ? Price - (Price * (DiscountPercentage.Value / 100m))
            : Price;

        public enSeason Season { get; set; }

        public enGender Gender { get; set; }

        public enType Type { get; set; }

        public string Image { get; set; } = string.Empty;

        public enOccasion Occasion { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime DeletedAt { get; set; }

        public decimal? DiscountPercentage { get; set; }

        public DateTime? DiscountStartDate { get; set; }

        public DateTime? DiscountEndDate { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

        public ICollection<Rating> Ratings { get; set; } = new List<Rating>();

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();

        public ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();

        public ICollection<ProductVariant> ProductVariants { get; set; } = new List<ProductVariant>();
    }
}
