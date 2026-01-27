using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddYedekParcalarNav : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "YedekParcaId",
                table: "YedekParcalar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_YedekParcalar_YedekParcaId",
                table: "YedekParcalar",
                column: "YedekParcaId");

            migrationBuilder.AddForeignKey(
                name: "FK_YedekParcalar_YedekParcalar_YedekParcaId",
                table: "YedekParcalar",
                column: "YedekParcaId",
                principalTable: "YedekParcalar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_YedekParcalar_YedekParcalar_YedekParcaId",
                table: "YedekParcalar");

            migrationBuilder.DropIndex(
                name: "IX_YedekParcalar_YedekParcaId",
                table: "YedekParcalar");

            migrationBuilder.DropColumn(
                name: "YedekParcaId",
                table: "YedekParcalar");
        }
    }
}
