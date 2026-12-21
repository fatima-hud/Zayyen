using Zayyen.Core.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Zayyen.Infrastructure.Configurations
 {
    public class OrderItemConfiguration : IEntityTypeConfiguration <OrderItem >
     {
        public void Configure(EntityTypeBuilder <OrderItem > builder)
         {
            builder.Property(p => p.Price).HasPrecision(18, 2);
            builder.Property(e => e.Size).HasConversion <string >();
            builder.Property(e => e.FulfillmentStatus).HasConversion <string >();
            builder
            .HasOne(oi => oi.Order)
            .WithMany(o => o.Items)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
            builder
            .HasOne(oi => oi.Product)
            .WithMany(o => o.OrderItems)
            .HasForeignKey(oi => oi.ProductId)
            .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
