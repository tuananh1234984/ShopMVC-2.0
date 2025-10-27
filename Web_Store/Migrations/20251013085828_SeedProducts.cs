using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Web_Store.Migrations
{
    /// <inheritdoc />
    public partial class SeedProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ImageUrl",
                table: "Products",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "Price",
                table: "Products",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Description", "Name" },
                values: new object[,]
                {
                    { 1, "General products A", "Category A" },
                    { 2, "General products B", "Category B" },
                    { 3, "General products C", "Category C" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Description", "ImageUrl", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "Product 01", "https://picsum.photos/seed/product01/400/400", "Ut eu feugiat", 100m },
                    { 2, 1, "Product 02", "https://picsum.photos/seed/product02/400/400", "Curabitur et turpis", 200m },
                    { 3, 1, "Product 03", "https://picsum.photos/seed/product03/400/400", "Mauris consectetur", 120m },
                    { 4, 2, "Product 04", "https://picsum.photos/seed/product04/400/400", "Proin volutpat", 260m },
                    { 5, 2, "Product 05", "https://picsum.photos/seed/product05/400/400", "Aenean tempus", 80m },
                    { 6, 2, "Product 06", "https://picsum.photos/seed/product06/400/400", "Nulla luctus urna", 193m },
                    { 7, 3, "Product 07", "https://picsum.photos/seed/product07/400/400", "Pellentesque egestas", 30m },
                    { 8, 3, "Product 08", "https://picsum.photos/seed/product08/400/400", "Suspendisse porttitor", 220m },
                    { 9, 3, "Product 09", "https://picsum.photos/seed/product09/400/400", "Nam vehicula", 65m }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "ImageUrl",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Price",
                table: "Products");
        }
    }
}
