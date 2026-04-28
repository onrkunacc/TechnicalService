using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCihazBelgeleri : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Schema zaten var, RenameTable satırları KALDIRILDI
            // (tablolar zaten teknikoz schema'sında veya dbo'da, taşımaya gerek yok)

            migrationBuilder.CreateTable(
                name: "CihazBelgeleri",
                columns: table => new
                {
                    CihazBelgeId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CihazId = table.Column<int>(type: "int", nullable: false),
                    BelgeAdi = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    BelgeTuru = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    OrijinalDosyaAdi = table.Column<string>(type: "nvarchar(260)", maxLength: 260, nullable: false),
                    DosyaUzantisi = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    MimeType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BoyutByte = table.Column<long>(type: "bigint", nullable: false),
                    StoragePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    YukleyenKullaniciId = table.Column<int>(type: "int", nullable: true),
                    YuklemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IsDeleted = table.Column<bool>(type: "bit", nullable: false),
                    SilinmeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CihazBelgeleri", x => x.CihazBelgeId);
                    table.ForeignKey(
                        name: "FK_CihazBelgeleri_Cihazlar_CihazId",
                        column: x => x.CihazId,
                        principalTable: "Cihazlar",
                        principalColumn: "CihazId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CihazBelgeleri_Kullanicilar_YukleyenKullaniciId",
                        column: x => x.YukleyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CihazBelgeleri_CihazId",
                table: "CihazBelgeleri",
                column: "CihazId");

            migrationBuilder.CreateIndex(
                name: "IX_CihazBelgeleri_YukleyenKullaniciId",
                table: "CihazBelgeleri",
                column: "YukleyenKullaniciId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CihazBelgeleri");
        }
    }
}