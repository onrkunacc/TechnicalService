using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateYardimciBirimService : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_YardimciBirimServisler_ProblemAciklamalari_ProblemAciklamaId",
                table: "YardimciBirimServisler");

            migrationBuilder.DropIndex(
                name: "IX_YardimciBirimServisler_ProblemAciklamaId",
                table: "YardimciBirimServisler");

            migrationBuilder.DropColumn(
                name: "ProblemAciklamaId",
                table: "YardimciBirimServisler");

            migrationBuilder.RenameColumn(
                name: "AcmaTarihi",
                table: "YardimciBirimServisler",
                newName: "DuzenlemeTarih");

            migrationBuilder.AddColumn<string>(
                name: "Problem",
                table: "YardimciBirimServisler",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Problem",
                table: "YardimciBirimServisler");

            migrationBuilder.RenameColumn(
                name: "DuzenlemeTarih",
                table: "YardimciBirimServisler",
                newName: "AcmaTarihi");

            migrationBuilder.AddColumn<int>(
                name: "ProblemAciklamaId",
                table: "YardimciBirimServisler",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimServisler_ProblemAciklamaId",
                table: "YardimciBirimServisler",
                column: "ProblemAciklamaId");

            migrationBuilder.AddForeignKey(
                name: "FK_YardimciBirimServisler_ProblemAciklamalari_ProblemAciklamaId",
                table: "YardimciBirimServisler",
                column: "ProblemAciklamaId",
                principalTable: "ProblemAciklamalari",
                principalColumn: "Id");
        }
    }
}
