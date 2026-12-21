using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Zayyen.Infrastructure.Configurations
{
    public class StoreFollowerConfiguration : IEntityTypeConfiguration<StoreFollower>
    {
        public void Configure(EntityTypeBuilder<StoreFollower> builder)
        {
            builder
            .HasIndex(pr => new
            {
                pr.StoreId,
                pr.UserId
            }
            )
            .IsUnique();
            builder.HasOne(sf => sf.User)
            .WithMany(u => u.StoreFollowers)
            .HasForeignKey(sf => sf.UserId)
            .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(e => e.Store)
            .WithMany(s => s.StoreFollowers)
            .HasForeignKey(sf => sf.StoreId)
            .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
