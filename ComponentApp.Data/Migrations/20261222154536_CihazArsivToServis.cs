using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class CihazArsivToServis : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "CihazAdiArsiv",
                schema: "teknikoz",
                table: "Servisler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CihazSeriNoArsiv",
                schema: "teknikoz",
                table: "Servisler",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CihazAdiArsiv",
                schema: "teknikoz",
                table: "Servisler");

            migrationBuilder.DropColumn(
                name: "CihazSeriNoArsiv",
                schema: "teknikoz",
                table: "Servisler");
        }
    }
}
