using icons_uni.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace icons_uni.Data.EntityTypeConfigurations
{
    public class IconEntityTypeConfiguration : IEntityTypeConfiguration<Icon>
    {
        public void Configure(EntityTypeBuilder<Icon> builder)
        {
            builder.HasMany(i => i.Reviews)
                .WithOne(r => r.Icon)
                .HasForeignKey(r => r.IconId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
