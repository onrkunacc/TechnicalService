using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class ServisFormUpdate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CagriNedenleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CagriNedenleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Durumlar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Durumlar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MudahaleTipleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MudahaleTipleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ProblemAciklamalari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ProblemAciklamalari", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Servisler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KurumId = table.Column<int>(type: "int", nullable: false),
                    Birim = table.Column<int>(type: "int", nullable: true),
                    CihazId = table.Column<int>(type: "int", nullable: true),
                    FormNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CagriAlinmaTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Detay = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YapilanIsler = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KaydiYapan = table.Column<int>(type: "int", nullable: true),
                    KayitTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    AcanPersonel = table.Column<int>(type: "int", nullable: true),
                    Personel = table.Column<int>(type: "int", nullable: true),
                    DigerPersoneller = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CozumTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KapandiMi = table.Column<bool>(type: "bit", nullable: false),
                    KapanmaTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Kapatan = table.Column<int>(type: "int", nullable: true),
                    Islem = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IslemTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    YedekParcalar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Durum = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeyahatSaat = table.Column<int>(type: "int", nullable: true),
                    SeyahatDakika = table.Column<int>(type: "int", nullable: true),
                    CalismaSaat = table.Column<int>(type: "int", nullable: true),
                    CalismaDakika = table.Column<int>(type: "int", nullable: true),
                    SeyahatBaslangic = table.Column<DateTime>(type: "datetime2", nullable: true),
                    SeyahatBitis = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CalismaBaslangic = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CalismaBitis = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CagriNedeni = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DuzenlemeTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    LabPersonel = table.Column<int>(type: "int", nullable: true),
                    KayitYapanKullaniciKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servisler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Servisler_Cihazlar_CihazId",
                        column: x => x.CihazId,
                        principalTable: "Cihazlar",
                        principalColumn: "CihazId");
                    table.ForeignKey(
                        name: "FK_Servisler_Hastaneler_KurumId",
                        column: x => x.KurumId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Servisler_Kullanicilar_KayitYapanKullaniciKullaniciId",
                        column: x => x.KayitYapanKullaniciKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                });

            migrationBuilder.CreateTable(
                name: "YedekParcalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParcaNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    ParcaId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_YedekParcalar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_YedekParcalar_Parcalar_ParcaId",
                        column: x => x.ParcaId,
                        principalTable: "Parcalar",
                        principalColumn: "ParcaId");
                });

            migrationBuilder.CreateTable(
                name: "ParcaHareketleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParcaId = table.Column<int>(type: "int", nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    ServisId = table.Column<int>(type: "int", nullable: false),
                    KullaniciId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ParcaHareketleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ParcaHareketleri_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParcaHareketleri_Parcalar_ParcaId",
                        column: x => x.ParcaId,
                        principalTable: "Parcalar",
                        principalColumn: "ParcaId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ParcaHareketleri_Servisler_ServisId",
                        column: x => x.ServisId,
                        principalTable: "Servisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ServisMudahaleleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ServisId = table.Column<int>(type: "int", nullable: false),
                    Baslangic = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Bitis = table.Column<DateTime>(type: "datetime2", nullable: true),
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    MudahaleEdenler = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TipId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ServisMudahaleleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ServisMudahaleleri_Kullanicilar_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ServisMudahaleleri_MudahaleTipleri_TipId",
                        column: x => x.TipId,
                        principalTable: "MudahaleTipleri",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ServisMudahaleleri_Servisler_ServisId",
                        column: x => x.ServisId,
                        principalTable: "Servisler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ParcaHareketleri_KullaniciId",
                table: "ParcaHareketleri",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_ParcaHareketleri_ParcaId",
                table: "ParcaHareketleri",
                column: "ParcaId");

            migrationBuilder.CreateIndex(
                name: "IX_ParcaHareketleri_ServisId",
                table: "ParcaHareketleri",
                column: "ServisId");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_CihazId",
                table: "Servisler",
                column: "CihazId");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_KayitYapanKullaniciKullaniciId",
                table: "Servisler",
                column: "KayitYapanKullaniciKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_KurumId",
                table: "Servisler",
                column: "KurumId");

            migrationBuilder.CreateIndex(
                name: "IX_ServisMudahaleleri_PersonelId",
                table: "ServisMudahaleleri",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_ServisMudahaleleri_ServisId",
                table: "ServisMudahaleleri",
                column: "ServisId");

            migrationBuilder.CreateIndex(
                name: "IX_ServisMudahaleleri_TipId",
                table: "ServisMudahaleleri",
                column: "TipId");

            migrationBuilder.CreateIndex(
                name: "IX_YedekParcalar_ParcaId",
                table: "YedekParcalar",
                column: "ParcaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CagriNedenleri");

            migrationBuilder.DropTable(
                name: "Durumlar");

            migrationBuilder.DropTable(
                name: "ParcaHareketleri");

            migrationBuilder.DropTable(
                name: "ProblemAciklamalari");

            migrationBuilder.DropTable(
                name: "ServisMudahaleleri");

            migrationBuilder.DropTable(
                name: "YedekParcalar");

            migrationBuilder.DropTable(
                name: "MudahaleTipleri");

            migrationBuilder.DropTable(
                name: "Servisler");
        }
    }
}
