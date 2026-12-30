using icons_uni.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace icons_uni.Data.EntityTypeConfigurations
{
    public class IconEntityTypeConfiguration : IEntityTypeConfiguration<Icon>
    {
        public void Configure(EntityTypeBuilder<Icon> builder)
        {
            List<Icon> icons = new List<Icon>()
            {
                new Icon
                {
                    Id = 1,
                    Title = "Noelle Silva",
                    ImageUrl =
                        "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpaperaccess.com%2Ffull%2F2156811.jpg&f=1&nofb=1&ipt=c161942975568dd4685e163a2b244dbb4653180d1aece4a1f90543909d0798ba&ipo=images",
                    Description =
                        "Noelle Silva 「ノエル・シルヴァ Noeru Shiruva」 is the second daughter of the Clover Kingdom's House Silva, one of its royal families. She is also a 3rd Class Senior Magic Knight of the Black Bull and Royal Knights squads",
                    Rating = 4.5M,
                    UserId = "a10da697-768a-4f6e-a33f-9334218d87d3"
                },
                new Icon
                {
                    Id = 2,
                    Title = "Byakuya Kuchiki",
                    ImageUrl =
                        "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fcdn.pfps.gg%2Fpfps%2F3724-byakuya-kuchiki-profile-icon.png&f=1&nofb=1&ipt=f8c01abe802c011b301edc0492f6c2a27c66481c43f2807c4b100237cad32d4c&ipo=images",
                    Description =
                        "Byakuya Kuchiki (朽木 白哉, Kuchiki Byakuya) is the 28th head of the Kuchiki Clan, one of the four great noble houses in Soul Society. A Shinigami, he is also the captain of the 6th Division in the Gotei 13. His incumbent lieutenant is Renji Abarai, promoted after the retirement of Ginjirō Shirogane",
                    Rating = 4.0M,
                    UserId = "157dae29-a8cb-4f8a-a7a4-bc16a51c3cfb"
                },
                new Icon
                {
                    Id = 3,
                    Title = "Fuegoleon Vermillion",
                    ImageUrl =
                        "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fgeekozi.com%2Fwp-content%2Fuploads%2FFuegoleon_Vermillion-Black_Clover-Metal_Print_Wall_Art-Product_Original_Image-683x1024.webp&f=1&nofb=1&ipt=36c268c4e9475d7954e0844f0f4ea5588a8b0b128499c405ed51e6136f65a738&ipo=images",
                    Description =
                        "Fuegoleon Vermillion 「フエゴレオン・ヴァーミリオン Fuegoreon Vāmirion」is a nobleman and the first son of the Clover Kingdom's House Vermillion, one of its royal families.He is also the captain of the Crimson Lion squad of the Magic Knights.He is temporarily replaced by his older sister, Mereoleona, while he is in a coma, and later returns to his position after recovering.",
                    Rating = 0,
                    UserId = "f19df750-f99b-4008-b404-7f03cf19e1eb"
                },
            };

            builder.HasData(icons);

            builder.HasMany(i => i.Reviews)
                .WithOne(r => r.Icon)
                .HasForeignKey(r => r.IconId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(i => i.Rating)
                .HasPrecision(3, 2);
        }
    }
}
