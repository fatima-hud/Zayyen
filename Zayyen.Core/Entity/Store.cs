namespace Zayyen.Core.Entity
{
    public class Store
    {
        public int Id { get; set; }
        public string OwnerId { get; set; } = null!;
        public User Owner { get; set; } = null!;
        public string StoreName { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string Address { get; set; } = null!;
        public string? Logo { get; set; }
        public string? FeaturedImage { get; set; }
        public bool IsActive { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public TimeSpan WorkingHoursStart { get; set; }
        public TimeSpan WorkingHoursEnd { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ApprovedAt { get; set; }
        public DateTime? RejectedAt { get; set; }
        public string? Note { get; set; }
        public enStoreStatus StoreStatus { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
        public ICollection<User> Employees { get; set; } = new List<User>();
        public ICollection<Product> Products { get; set; } = new List<Product>();
        public ICollection<Document> StoreDocuments { get; set; } = new List<Document>();
        public ICollection<StoreCategory> StoreCategories { get; set; } = new List<StoreCategory>();
        public ICollection<StoreFollower> StoreFollowers { get; set; } = new List<StoreFollower>();
    }
}
