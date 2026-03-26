using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCihazHareketModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CihazHareketleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CihazId = table.Column<int>(type: "int", nullable: false),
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
                    table.PrimaryKey("PK_CihazHareketleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CihazHareketleri_Cihazlar_CihazId",
                        column: x => x.CihazId,
                        principalTable: "Cihazlar",
                        principalColumn: "CihazId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CihazHareketleri_Hastaneler_EskiHastaneId",
                        column: x => x.EskiHastaneId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId");
                    table.ForeignKey(
                        name: "FK_CihazHareketleri_Hastaneler_YeniHastaneId",
                        column: x => x.YeniHastaneId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId");
                    table.ForeignKey(
                        name: "FK_CihazHareketleri_Kullanicilar_KaydedenKullaniciId",
                        column: x => x.KaydedenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_CihazHareketleri_CihazId",
                table: "CihazHareketleri",
                column: "CihazId");

            migrationBuilder.CreateIndex(
                name: "IX_CihazHareketleri_EskiHastaneId",
                table: "CihazHareketleri",
                column: "EskiHastaneId");

            migrationBuilder.CreateIndex(
                name: "IX_CihazHareketleri_KaydedenKullaniciId",
                table: "CihazHareketleri",
                column: "KaydedenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_CihazHareketleri_YeniHastaneId",
                table: "CihazHareketleri",
                column: "YeniHastaneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CihazHareketleri");
        }
    }
}
