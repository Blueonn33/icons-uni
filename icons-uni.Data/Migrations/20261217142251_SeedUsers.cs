using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace icons_uni.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "admin-role", "admin-role-stamp", "Admin", "ADMIN" },
                    { "moderator-role", "mod-role-stamp", "Moderator", "MODERATOR" },
                    { "user-role", "user-role-stamp", "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "Email", "EmailConfirmed", "LockoutEnabled", "LockoutEnd", "Name", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ProfilePicUrl", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "157dae29-a8cb-4f8a-a7a4-bc16a51c3cfb", 0, "user-con-stamp", "nerozero@gmail.com", true, false, null, "Secre Swallowtail", "NEROZERO@GMAIL.COM", "NEROZERO@GMAIL.COM", "<HASH_FOR_NERO_123>", null, false, "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse1.mm.bing.net%2Fth%2Fid%2FOIP.XL-tj5l4maurM2adRyt6sQAAAA%3Fr%3D0%26pid%3DApi&f=1&ipt=930b533b0d9c39b3066ce2de97a4765a20c852d2ebbc10d3ff31eaa452695630&ipo=images", "user-security-stamp", false, "nerozero@gmail.com" },
                    { "a10da697-768a-4f6e-a33f-9334218d87d3", 0, "admin-con-stamp", "nozell@gmail.com", true, false, null, "Nozel Silva", "NOZELL@GMAIL.COM", "NOZELL@GMAIL.COM", "<HASH_FOR_NOZEL_123>", null, false, "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Ftse1.mm.bing.net%2Fth%2Fid%2FOIP.fU9kF4nC0iojRC6UQHXTFAHaFC%3Fr%3D0%26pid%3DApi&f=1&ipt=0979ab3087aee80ca4420893f211bed296fc889d5ed4126bba4d6ba1237ba028&ipo=images", "admin-security-stamp", false, "nozell@gmail.com" },
                    { "f19df750-f99b-4008-b404-7f03cf19e1eb", 0, "mod-con-stamp", "mvermillion1@gmail.com", true, false, null, "Mimosa Vermillion", "MVERMILLION1@GMAIL.COM", "MVERMILLION1@GMAIL.COM", "<HASH_FOR_MIMOSA_123>", null, false, "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpapers.com%2Fimages%2Fhd%2Fmimosa-vermillion-anime-portrait-ethrnv1hg3ktjz6e.jpg&f=1&nofb=1&ipt=ee79ca92efb7b81fc43be93683bb949c1fbac64165b194fc078e385ce2a67cc3&ipo=images", "mod-security-stamp", false, "mvermillion1@gmail.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "user-role", "157dae29-a8cb-4f8a-a7a4-bc16a51c3cfb" },
                    { "admin-role", "a10da697-768a-4f6e-a33f-9334218d87d3" },
                    { "moderator-role", "f19df750-f99b-4008-b404-7f03cf19e1eb" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "user-role", "157dae29-a8cb-4f8a-a7a4-bc16a51c3cfb" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "admin-role", "a10da697-768a-4f6e-a33f-9334218d87d3" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "moderator-role", "f19df750-f99b-4008-b404-7f03cf19e1eb" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "admin-role");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "moderator-role");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "user-role");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "157dae29-a8cb-4f8a-a7a4-bc16a51c3cfb");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "a10da697-768a-4f6e-a33f-9334218d87d3");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "f19df750-f99b-4008-b404-7f03cf19e1eb");
        }
    }
}
