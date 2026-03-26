using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCihazSorumlusuProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SorumluKullaniciId",
                table: "Cihazlar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cihazlar_SorumluKullaniciId",
                table: "Cihazlar",
                column: "SorumluKullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Cihazlar_Kullanicilar_SorumluKullaniciId",
                table: "Cihazlar",
                column: "SorumluKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Cihazlar_Kullanicilar_SorumluKullaniciId",
                table: "Cihazlar");

            migrationBuilder.DropIndex(
                name: "IX_Cihazlar_SorumluKullaniciId",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "SorumluKullaniciId",
                table: "Cihazlar");
        }
    }
}
