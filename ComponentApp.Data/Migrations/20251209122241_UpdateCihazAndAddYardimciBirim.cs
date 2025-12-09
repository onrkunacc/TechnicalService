using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCihazAndAddYardimciBirim : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "CihazAdi",
                table: "Cihazlar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "AktifIslem",
                table: "Cihazlar",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Durum",
                table: "Cihazlar",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "GuncellemeTarihi",
                table: "Cihazlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "KayitTarihi",
                table: "Cihazlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Konum",
                table: "Cihazlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SonBakimTarihi",
                table: "Cihazlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "SonServisId",
                table: "Cihazlar",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "YardimciBirimler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BirimAdi = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Marka = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Model = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    SeriNo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    HastaneId = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Konum = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    KurulumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SonBakimTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Notlar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YardimciBirimler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YardimciBirimler_Hastaneler_HastaneId",
                        column: x => x.HastaneId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimler_HastaneId",
                table: "YardimciBirimler",
                column: "HastaneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "YardimciBirimler");

            migrationBuilder.DropColumn(
                name: "AktifIslem",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "GuncellemeTarihi",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "KayitTarihi",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "Konum",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "SonBakimTarihi",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "SonServisId",
                table: "Cihazlar");

            migrationBuilder.AlterColumn<string>(
                name: "CihazAdi",
                table: "Cihazlar",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");
        }
    }
}
