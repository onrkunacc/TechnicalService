using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class LabPersonelAdiUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Servisler_Kullanicilar_LabPersonelId",
                table: "Servisler");

            migrationBuilder.DropIndex(
                name: "IX_Servisler_LabPersonelId",
                table: "Servisler");

            migrationBuilder.DropColumn(
                name: "LabPersonelId",
                table: "Servisler");

            migrationBuilder.AddColumn<string>(
                name: "LabPersonelAdi",
                table: "Servisler",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "LabPersonelAdi",
                table: "Servisler");

            migrationBuilder.AddColumn<int>(
                name: "LabPersonelId",
                table: "Servisler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_LabPersonelId",
                table: "Servisler",
                column: "LabPersonelId");

            migrationBuilder.AddForeignKey(
                name: "FK_Servisler_Kullanicilar_LabPersonelId",
                table: "Servisler",
                column: "LabPersonelId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");
        }
    }
}
