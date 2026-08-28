using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIstekGecikmeBildirim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "GecikmeBildirimGonderildi",
                table: "Istekler",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "GecikmeBildirimGonderildi",
                table: "Istekler");
        }
    }
}
