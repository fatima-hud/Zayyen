using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zayyen.Core.Entity; // تأكدي من namespace الخاص بـ ProductVariant

namespace Zayyen.Infrastructure.Configurations
{
    public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.HasQueryFilter(e => !e.IsDeleted);

            builder.HasIndex(e => new
            {
                e.ProductId,
                e.Color,
                e.Size
            })
                .IsUnique()
                .HasFilter("[Size] IS NOT NULL AND [IsDeleted] = 0");

            builder.HasIndex(e => new
            {
                e.ProductId,
                e.Color
            })
                .IsUnique()
                .HasFilter("[Size] IS NULL AND [IsDeleted] = 0");

            builder.ToTable(t =>
                t.HasCheckConstraint(
                    "CK_ProductVariant_Quantity",
                    "[Quantity] >= 0"));

            builder.Property(e => e.Size)
                .HasConversion<string>();

            builder
                .HasMany(pv => pv.OrderItems)
                .WithOne(oi => oi.ProductVariant)
                .HasForeignKey(i => i.ProductVariantId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}