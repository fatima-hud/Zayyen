using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Zayyen.Infrastructure.Configurations
{
    public class DocumentConfiguration : IEntityTypeConfiguration<Document>
    {
        public void Configure(EntityTypeBuilder<Document> builder)
        {
            builder.Property(e => e.OwnerType).HasConversion<string>();
            builder.Property(e => e.FileType).HasConversion<string>();
        }
    }
}
