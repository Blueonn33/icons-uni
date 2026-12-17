using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static icons_uni.Data.Constants.ApplicationConstants;
using static icons_uni.Data.Constants.Roles;

namespace icons_uni.Data.EntityTypeConfigurations
{
    public class RoleEntityTypeConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
                new IdentityRole
                {
                    Id = AdminRoleId,
                    Name = Admin,
                    NormalizedName = Admin.ToUpperInvariant(),
                    ConcurrencyStamp = "admin-role-stamp"
                },
                new IdentityRole
                {
                    Id = ModeratorRoleId,
                    Name = Moderator,
                    NormalizedName = Moderator.ToUpperInvariant(),
                    ConcurrencyStamp = "mod-role-stamp"
                },
                new IdentityRole
                {
                    Id = UserRoleId,
                    Name = User,
                    NormalizedName = User.ToUpperInvariant(),
                    ConcurrencyStamp = "user-role-stamp"
                }
            );
        }
    }
}
