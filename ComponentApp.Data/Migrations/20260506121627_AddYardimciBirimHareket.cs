using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddYardimciBirimHareket : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "YardimciBirimHareketleri",
                schema: "teknikoz",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    YardimciBirimId = table.Column<int>(type: "int", nullable: false),
                    Tip = table.Column<int>(type: "int", nullable: false),
                    EskiHastaneId = table.Column<int>(type: "int", nullable: true),
                    YeniHastaneId = table.Column<int>(type: "int", nullable: true),
                    EskiKonum = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    YeniKonum = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    BakimAciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    BakimTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Not = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    KaydedenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YardimciBirimHareketleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YardimciBirimHareketleri_Hastaneler_EskiHastaneId",
                        column: x => x.EskiHastaneId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId");
                    table.ForeignKey(
                        name: "FK_YardimciBirimHareketleri_Hastaneler_YeniHastaneId",
                        column: x => x.YeniHastaneId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId");
                    table.ForeignKey(
                        name: "FK_YardimciBirimHareketleri_Kullanicilar_KaydedenKullaniciId",
                        column: x => x.KaydedenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_YardimciBirimHareketleri_YardimciBirimler_YardimciBirimId",
                        column: x => x.YardimciBirimId,
                        principalSchema: "teknikoz",
                        principalTable: "YardimciBirimler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimHareketleri_EskiHastaneId",
                schema: "teknikoz",
                table: "YardimciBirimHareketleri",
                column: "EskiHastaneId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimHareketleri_KaydedenKullaniciId",
                schema: "teknikoz",
                table: "YardimciBirimHareketleri",
                column: "KaydedenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimHareketleri_YardimciBirimId",
                schema: "teknikoz",
                table: "YardimciBirimHareketleri",
                column: "YardimciBirimId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimHareketleri_YeniHastaneId",
                schema: "teknikoz",
                table: "YardimciBirimHareketleri",
                column: "YeniHastaneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "YardimciBirimHareketleri",
                schema: "teknikoz");
        }
    }
}
