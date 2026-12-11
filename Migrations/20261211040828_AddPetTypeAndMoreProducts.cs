using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PetStoreWeb.Migrations
{
    /// <inheritdoc />
    public partial class AddPetTypeAndMoreProducts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PetType",
                table: "Products",
                type: "varchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "ImageUrl", "PetType" },
                values: new object[] { "https://placehold.co/300x200/FDEBD0/E67E22?text=Cat+Chicken+Can", "Cat" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "ImageUrl", "PetType" },
                values: new object[] { "https://placehold.co/300x200/FDEBD0/E67E22?text=Cat+Freeze+Dried", "Cat" });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 3,
                column: "PetType",
                value: "Cat");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PetType",
                table: "Products");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "ImageUrl",
                value: "https://placehold.co/300x200/FDEBD0/E67E22?text=Chicken+Can");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "ImageUrl",
                value: "https://placehold.co/300x200/FDEBD0/E67E22?text=Freeze+Dried");
        }
    }
}
