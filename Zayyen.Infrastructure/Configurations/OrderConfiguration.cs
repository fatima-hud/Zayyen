using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Zayyen.Infrastructure.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.TotalPrice).HasPrecision(18, 2);
            builder.Property(e => e.Status).HasConversion<string>();
            builder.HasOne(o => o.Driver)
            .WithMany(u => u.DriverOrders)
            .HasForeignKey(o => o.DriverId)
            .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
