using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddGenelBelgeModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GenelBelgeler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BelgeAdi = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    DosyaAdi = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    OrijinalAd = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Uzanti = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    BoyutBytes = table.Column<long>(type: "bigint", nullable: false),
                    YukleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    YuklemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenelBelgeler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GenelBelgeler_Kullanicilar_YukleyenKullaniciId",
                        column: x => x.YukleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                });

            migrationBuilder.CreateTable(
                name: "GenelBelgeOkumalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    SonGorulmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GenelBelgeOkumalari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_GenelBelgeOkumalari_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GenelBelgeler_YukleyenKullaniciId",
                table: "GenelBelgeler",
                column: "YukleyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_GenelBelgeOkumalari_KullaniciId",
                table: "GenelBelgeOkumalari",
                column: "KullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GenelBelgeler");

            migrationBuilder.DropTable(
                name: "GenelBelgeOkumalari");
        }
    }
}
