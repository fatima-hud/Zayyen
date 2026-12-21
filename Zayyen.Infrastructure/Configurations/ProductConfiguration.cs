using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zayyen.Core.Entity; // تأكدي من namespace الخاص بـ Product

namespace Zayyen.Infrastructure.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(e => e.Name)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(e => e.Description)
                .HasMaxLength(250);

            builder.Property(e => e.Image)
                .HasMaxLength(500);

            builder.Property(p => p.DiscountPercentage)
                .HasColumnType("decimal(5,2)");

            builder.Property(p => p.Price)
                .HasColumnType("decimal(18,2)")
                .IsRequired();

            builder.Property(e => e.Type).HasConversion<string>();
            builder.Property(e => e.Gender).HasConversion<string>();
            builder.Property(e => e.Season).HasConversion<string>();
            builder.Property(e => e.Occasion).HasConversion<string>();

            builder.HasQueryFilter(p => !p.IsDeleted && p.Store.IsActive);

            builder.HasMany(e => e.Ratings)
                .WithOne(e => e.Product)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(e => e.ProductImages)
                .WithOne(e => e.Product)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(e => e.ProductVariants)
                .WithOne(e => e.Product)
                .HasForeignKey(e => e.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Product_Price",
                    "[Price] > 0");

                t.HasCheckConstraint(
                    "CK_Product_Discount",
                    "[DiscountPercentage] IS NULL OR ([DiscountPercentage] >= 0 AND [DiscountPercentage] <= 100)");

                t.HasCheckConstraint(
                    "CK_Product_DiscountDates",
                    "[DiscountStartDate] IS NULL OR [DiscountEndDate] IS NULL OR [DiscountEndDate] >= [DiscountStartDate]");
            });
        }
    }
}