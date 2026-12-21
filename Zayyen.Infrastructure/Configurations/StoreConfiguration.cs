using Zayyen.Core.Entity;
using Zayyen.Core.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Infrastructure.Configurations
 {
    public class StoreConfiguration : IEntityTypeConfiguration <Store >
     {
        public void Configure(EntityTypeBuilder <Store > builder)
         {
            builder.Property(e => e.StoreName).HasMaxLength(50);
            builder.Property(e => e.Description).HasMaxLength(100);
         
            builder.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()").ValueGeneratedOnAdd();
            builder.Property(e => e.StoreStatus).HasDefaultValue(enStoreStatus.Pending);
            builder.HasQueryFilter(builder => !builder.IsDeleted);
            builder.Property(e => e.StoreStatus).HasConversion <string >();
            builder.HasMany(e => e.Products).WithOne(e => e.Store).HasForeignKey(e => e.StoreId).OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(e => e.Owner).WithMany(e => e.Stores).HasForeignKey(e => e.OwnerId).OnDelete(DeleteBehavior.Restrict);
            builder.HasMany(e => e.StoreCategories).WithOne(e => e.Store).HasForeignKey(e => e.StoreId).OnDelete(DeleteBehavior.Restrict);
        }
    }
}
