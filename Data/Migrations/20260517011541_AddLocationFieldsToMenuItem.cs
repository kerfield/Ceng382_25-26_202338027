using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CareBite.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddLocationFieldsToMenuItem : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Latitude",
                table: "MenuItems",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "LocationName",
                table: "MenuItems",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Longitude",
                table: "MenuItems",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Latitude",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "LocationName",
                table: "MenuItems");

            migrationBuilder.DropColumn(
                name: "Longitude",
                table: "MenuItems");
        }
    }
}
