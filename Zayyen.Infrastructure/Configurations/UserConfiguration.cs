using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Zayyen.Core.Entity.Identity;
namespace Zayyen.Infrastructure.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(x => x.FirstName).HasMaxLength(50);
            builder.Property(x => x.Gender).HasConversion<string>();
            builder.Property(x => x.LastName).HasMaxLength(50);
            builder.Property(e => e.PhoneNumber).HasMaxLength(10);
        }
    }
}
