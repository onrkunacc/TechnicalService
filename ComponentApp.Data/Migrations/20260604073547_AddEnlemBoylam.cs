using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddEnlemBoylam : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<double>(
                name: "Boylam",
                table: "Hastaneler",
                type: "float",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "Enlem",
                table: "Hastaneler",
                type: "float",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Boylam",
                table: "Hastaneler");

            migrationBuilder.DropColumn(
                name: "Enlem",
                table: "Hastaneler");
        }
    }
}
