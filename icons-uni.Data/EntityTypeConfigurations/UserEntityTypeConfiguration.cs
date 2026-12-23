using icons_uni.Data.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace icons_uni.Data.EntityTypeConfigurations
{
    public class UserEntityTypeConfiguration : IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            List<ApplicationUser> users = new List<ApplicationUser>();

            // води до създаване на нов хеш при всяка миграция
            //var hasher = new PasswordHasher<ApplicationUser>();
            //user.PasswordHash = hasher.HashPassword(user, "Pass123!");

            var user1 = new ApplicationUser
            {
                Id = "a10da697-768a-4f6e-a33f-9334218d87d3",
                ProfilePicUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse1.mm.bing.net%2Fth%2Fid%2FOIP.fU9kF4nC0iojRC6UQHXTFAHaFC%3Fr%3D0%26pid%3DApi&f=1&ipt=0979ab3087aee80ca4420893f211bed296fc889d5ed4126bba4d6ba1237ba028&ipo=images",
                Email = "nozell@gmail.com",
                Name = "Nozel Silva",
                UserName = "nozell@gmail.com",
                NormalizedEmail = "NOZELL@GMAIL.COM",
                NormalizedUserName = "NOZELL@GMAIL.COM",
                EmailConfirmed = true,
                SecurityStamp = "admin-security-stamp",
                ConcurrencyStamp = "admin-con-stamp",
                PasswordHash = "AQAAAAIAAYagAAAAEJD5b/w0PIwqW4Bi4N2tw1RQBS/naDJ1z5SpXhblggV8XGZFaX2eH3tA1uAchBHmUQ=="
            };

            var user2 = new ApplicationUser
            {
                Id = "f19df750-f99b-4008-b404-7f03cf19e1eb",
                ProfilePicUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhd%2Fmimosa-vermillion-anime-portrait-ethrnv1hg3ktjz6e.jpg&f=1&nofb=1&ipt=ee79ca92efb7b81fc43be93683bb949c1fbac64165b194fc078e385ce2a67cc3&ipo=images",
                Email = "mvermillion1@gmail.com",
                Name = "Mimosa Vermillion",
                UserName = "mvermillion1@gmail.com",
                NormalizedEmail = "MVERMILLION1@GMAIL.COM",
                NormalizedUserName = "MVERMILLION1@GMAIL.COM",
                EmailConfirmed = true,
                SecurityStamp = "mod-security-stamp",
                ConcurrencyStamp = "mod-con-stamp",
                PasswordHash = "AQAAAAIAAYagAAAAEJleqgrV4NJ0XId+0qPG8FzRiQXIZVmydBxqnlxv3OCRPOzwm2k5mAqlM5u0gsPhOA=="
            };

            var user3 = new ApplicationUser
            {
                Id = "157dae29-a8cb-4f8a-a7a4-bc16a51c3cfb",
                ProfilePicUrl = "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse1.mm.bing.net%2Fth%2Fid%2FOIP.XL-tj5l4maurM2adRyt6sQAAAA%3Fr%3D0%26pid%3DApi&f=1&ipt=930b533b0d9c39b3066ce2de97a4765a20c852d2ebbc10d3ff31eaa452695630&ipo=images",
                Email = "nerozero@gmail.com",
                Name = "Secre Swallowtail",
                UserName = "nerozero@gmail.com",
                NormalizedEmail = "NEROZERO@GMAIL.COM",
                NormalizedUserName = "NEROZERO@GMAIL.COM",
                EmailConfirmed = true,
                SecurityStamp = "user-security-stamp",
                ConcurrencyStamp = "user-con-stamp",
                PasswordHash = "AQAAAAIAAYagAAAAEF+cmX36d6mH5SlI9JyEnzR+Bd2Ics1onJ6fugnKCfJnbRy69QrJ7+FCMpVSEoJfCw=="
            };

            users.AddRange(user1, user2, user3);
            builder.HasData(users);

            builder.HasMany(u => u.Icons)
                .WithOne(i => i.User)
                .HasForeignKey(i => i.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(u => u.Reviews)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
