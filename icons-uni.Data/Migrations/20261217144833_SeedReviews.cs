using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace icons_uni.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedReviews : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Comment", "IconId", "Rating", "UserId" },
                values: new object[,]
                {
                    { 1, "Чудесна снимка", 1, 5, "a10da697-768a-4f6e-a33f-9334218d87d3" },
                    { 2, "Става", 1, 4, "f19df750-f99b-4008-b404-7f03cf19e1eb" },
                    { 3, "Добра снимка", 2, 4, "f19df750-f99b-4008-b404-7f03cf19e1eb" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reviews",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
