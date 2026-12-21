using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zayyen.Core.Entity; // عدّلي الـ namespace إذا كان مختلفاً

namespace Zayyen.Infrastructure.Configurations
{
    public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.HasQueryFilter(e => !e.IsDeleted);

            builder.Property(e => e.Color)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(e => e.ColorHexCode)
                .IsRequired()
                .HasMaxLength(7);

            builder.Property(e => e.ImageUrl)
                .IsRequired()
                .HasMaxLength(500);

            builder.HasOne(e => e.Product)
                .WithMany(e => e.ProductImages)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade); // وحّديها مع ProductConfiguration

            builder.HasIndex(e => new
            {
                e.ProductId,
                e.Color,
                e.SortOrder
            });

            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_ProductImage_SortOrder",
                    "[SortOrder] >= 0"));
        }
    }
}