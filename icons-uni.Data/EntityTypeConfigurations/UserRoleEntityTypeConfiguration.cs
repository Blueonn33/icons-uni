using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using static icons_uni.Data.Constants.ApplicationConstants;

namespace icons_uni.Data.EntityTypeConfigurations
{
    public class UserRoleEntityTypeConfiguration : IEntityTypeConfiguration<IdentityUserRole<string>>
    {
        public void Configure(EntityTypeBuilder<IdentityUserRole<string>> builder)
        {
            builder.HasData(
                new IdentityUserRole<string>
                {
                    UserId = "a10da697-768a-4f6e-a33f-9334218d87d3",
                    RoleId = AdminRoleId
                },
                new IdentityUserRole<string>
                {
                    UserId = "f19df750-f99b-4008-b404-7f03cf19e1eb",
                    RoleId = ModeratorRoleId
                },
                new IdentityUserRole<string>
                {
                    UserId = "157dae29-a8cb-4f8a-a7a4-bc16a51c3cfb",
                    RoleId = UserRoleId
                }
            );
        }
    }
}
