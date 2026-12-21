using Zayyen.Core.Entity;
using Zayyen.Core.Entity.Identity; 
using Zayyen.Infrastructure.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Zayyen.Database
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.HasDefaultSchema("dbo");
            builder.ApplyConfigurationsFromAssembly(typeof(UserConfiguration).Assembly);
            builder.Entity<Product>().ToTable("Products", "dbo");
            builder.Entity<IdentityUser>().ToTable("Users", "identity");
            builder.Entity<IdentityRole>().ToTable("Roles", "identity");
            builder.Entity<IdentityUserRole<string>>().ToTable("UserRoles", "identity");
            builder.Entity<IdentityUserClaim<string>>().ToTable("UserClaims", "identity");
            builder.Entity<IdentityUserLogin<string>>().ToTable("UserLogins", "identity");
            builder.Entity<IdentityRoleClaim<string>>().ToTable("RoleClaims", "identity");
            builder.Entity<IdentityUserToken<string>>().ToTable("UserTokens", "identity");

            builder.Entity<User>()
                .HasMany(u => u.Messages)
                .WithOne(m => m.Sender)
                .HasForeignKey(m => m.SenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<User>()
                .HasMany(u => u.ComplaintsAsCustomer)
                .WithOne(c => c.Customer)
                .HasForeignKey(c => c.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<User>()
                .HasMany(u => u.ComplaintsAsStoreOwner)
                .WithOne(c => c.StoreOwner)
                .HasForeignKey(c => c.StoreOwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Complaint>()
                .HasMany(c => c.Messages)
                .WithOne(m => m.Complaint)
                .HasForeignKey(m => m.ComplaintId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<DeliverySetting>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.MinimumFee).HasPrecision(18, 2);
                e.Property(x => x.BaseFee).HasPrecision(18, 2);
                e.Property(x => x.PricePerKm).HasPrecision(18, 2);
                e.Property(x => x.ExtraStoreFee).HasPrecision(18, 2);
                e.HasData(new DeliverySetting
                {
                    Id = 1,
                    MinimumFee = 200,
                    BaseFee = 150,
                    PricePerKm = 40,
                    ExtraStoreFee = 50,
                    RoadFactor = 1.3,
                    MaxDistanceKm = 60,
                    UpdatedAt = new DateTime(2026, 12, 2, 0, 0, 0, DateTimeKind.Utc)
                });
            });
        }

        public DbSet<User> Users { get; set; }
       
        public DbSet<Category> Categories { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Rating> Ratings { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<CartItem> CartItems { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> Orderitems { get; set; }
       
        public DbSet<UserRefreshToken> UserRefreshTokens { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Document> Documents { get; set; }
        public DbSet<Complaint> Complaints { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<StoreCategory> StoreCategories { get; set; }
        public DbSet<Comment> Comments { get; set; }
    
        public DbSet<StoreFollower> StoreFollowers { get; set; }
        public DbSet<ExchangeRate> ExchangeRates { get; set; }
        public DbSet<DeliverySetting> DeliverySettings => Set<DeliverySetting>();
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<ProductVariant> ProductVariants { get; set; }
    }
}