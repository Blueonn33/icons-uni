using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace icons_uni.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedIcons : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Icons",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.InsertData(
                table: "Icons",
                columns: new[] { "Id", "Description", "ImageUrl", "Title", "UserId" },
                values: new object[,]
                {
                    { 1, "Noelle Silva 「ノエル・シルヴァ Noeru Shiruva」 is the second daughter of the Clover Kingdom's House Silva, one of its royal families. She is also a 3rd Class Senior Magic Knight of the Black Bull and Royal Knights squads", "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fwallpaperaccess.com%2Ffull%2F2156811.jpg&f=1&nofb=1&ipt=c161942975568dd4685e163a2b244dbb4653180d1aece4a1f90543909d0798ba&ipo=images", "Noelle Silva", "a10da697-768a-4f6e-a33f-9334218d87d3" },
                    { 2, "Byakuya Kuchiki (朽木 白哉, Kuchiki Byakuya) is the 28th head of the Kuchiki Clan, one of the four great noble houses in Soul Society. A Shinigami, he is also the captain of the 6th Division in the Gotei 13. His incumbent lieutenant is Renji Abarai, promoted after the retirement of Ginjirō Shirogane", "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fcdn.pfps.gg%2Fpfps%2F3724-byakuya-kuchiki-profile-icon.png&f=1&nofb=1&ipt=f8c01abe802c011b301edc0492f6c2a27c66481c43f2807c4b100237cad32d4c&ipo=images", "Buyakuya Kuchiki", "157dae29-a8cb-4f8a-a7a4-bc16a51c3cfb" },
                    { 3, "Fuegoleon Vermillion 「フエゴレオン・ヴァーミリオン Fuegoreon Vāmirion」is a nobleman and the first son of the Clover Kingdom's House Vermillion, one of its royal families.He is also the captain of the Crimson Lion squad of the Magic Knights.He is temporarily replaced by his older sister, Mereoleona, while he is in a coma, and later returns to his position after recovering.", "https://external-content.duckduckgo.com/iu/?u=https%3A%2F%2Fgeekozi.com%2Fwp-content%2Fuploads%2FFuegoleon_Vermillion-Black_Clover-Metal_Print_Wall_Art-Product_Original_Image-683x1024.webp&f=1&nofb=1&ipt=36c268c4e9475d7954e0844f0f4ea5588a8b0b128499c405ed51e6136f65a738&ipo=images", "Fuegoleon Vermillion", "f19df750-f99b-4008-b404-7f03cf19e1eb" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Icons",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AlterColumn<string>(
                name: "Description",
                table: "Icons",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(500)",
                oldMaxLength: 500);
        }
    }
}
