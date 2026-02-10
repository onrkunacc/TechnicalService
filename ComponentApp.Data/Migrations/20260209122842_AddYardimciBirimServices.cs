using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddYardimciBirimServices : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "YardimciBirimServisler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KurumId = table.Column<int>(type: "int", nullable: false),
                    YardimciBirimId = table.Column<int>(type: "int", nullable: false),
                    CagriNedeniId = table.Column<int>(type: "int", nullable: true),
                    ProblemAciklamaId = table.Column<int>(type: "int", nullable: true),
                    DurumId = table.Column<int>(type: "int", nullable: true),
                    PersonelId = table.Column<int>(type: "int", nullable: true),
                    KaydiYapanId = table.Column<int>(type: "int", nullable: true),
                    KapatanId = table.Column<int>(type: "int", nullable: true),
                    FormNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Detay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YapilanIsler = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LabPersonelAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CagriAlinmaTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CozumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KapanmaTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IslemTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KapandiMi = table.Column<bool>(type: "bit", nullable: false),
                    Islem = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YardimciBirimServisler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YardimciBirimServisler_CagriNedenleri_CagriNedeniId",
                        column: x => x.CagriNedeniId,
                        principalTable: "CagriNedenleri",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_YardimciBirimServisler_Durumlar_DurumId",
                        column: x => x.DurumId,
                        principalTable: "Durumlar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_YardimciBirimServisler_Hastaneler_KurumId",
                        column: x => x.KurumId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId");
                    table.ForeignKey(
                        name: "FK_YardimciBirimServisler_Kullanicilar_KapatanId",
                        column: x => x.KapatanId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_YardimciBirimServisler_Kullanicilar_KaydiYapanId",
                        column: x => x.KaydiYapanId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_YardimciBirimServisler_Kullanicilar_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                    table.ForeignKey(
                        name: "FK_YardimciBirimServisler_ProblemAciklamalari_ProblemAciklamaId",
                        column: x => x.ProblemAciklamaId,
                        principalTable: "ProblemAciklamalari",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_YardimciBirimServisler_YardimciBirimler_YardimciBirimId",
                        column: x => x.YardimciBirimId,
                        principalTable: "YardimciBirimler",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimServisler_CagriNedeniId",
                table: "YardimciBirimServisler",
                column: "CagriNedeniId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimServisler_DurumId",
                table: "YardimciBirimServisler",
                column: "DurumId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimServisler_KapatanId",
                table: "YardimciBirimServisler",
                column: "KapatanId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimServisler_KaydiYapanId",
                table: "YardimciBirimServisler",
                column: "KaydiYapanId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimServisler_KurumId",
                table: "YardimciBirimServisler",
                column: "KurumId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimServisler_PersonelId",
                table: "YardimciBirimServisler",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimServisler_ProblemAciklamaId",
                table: "YardimciBirimServisler",
                column: "ProblemAciklamaId");

            migrationBuilder.CreateIndex(
                name: "IX_YardimciBirimServisler_YardimciBirimId",
                table: "YardimciBirimServisler",
                column: "YardimciBirimId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "YardimciBirimServisler");
        }
    }
}
