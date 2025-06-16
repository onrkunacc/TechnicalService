using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aksiyonlar",
                columns: table => new
                {
                    AksiyonId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AksiyonTanimi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    TarihSaat = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aksiyonlar", x => x.AksiyonId);
                });

            migrationBuilder.CreateTable(
                name: "CertificateCounter",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    LastNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CertificateCounter", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FseKullanicilar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FseKullanicilar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GecmisIstekler",
                columns: table => new
                {
                    GecmisIstekId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IstekId = table.Column<int>(type: "int", nullable: false),
                    ParcaNo = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ParcaTanimi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    HastaneAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeriNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsteyenKullaniciAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AksiyonTanimi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KargoAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FseStok = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CmsTicketNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TarihSaat = table.Column<DateTime>(type: "datetime2", nullable: true, defaultValueSql: "GETDATE()"),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GeldiMi = table.Column<bool>(type: "bit", nullable: false),
                    GeldiTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GeldiKullaniciAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FseKullaniciAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FseKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GecmisIstekler", x => x.GecmisIstekId);
                });

            migrationBuilder.CreateTable(
                name: "Hastaneler",
                columns: table => new
                {
                    HastaneId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HastaneAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Yetkili = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hastaneler", x => x.HastaneId);
                });

            migrationBuilder.CreateTable(
                name: "Roller",
                columns: table => new
                {
                    RolId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    RolAdi = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roller", x => x.RolId);
                });

            migrationBuilder.CreateTable(
                name: "Stok_Parcalar",
                columns: table => new
                {
                    StokParcaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParcaAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ParcaSeriNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    StokDurumu = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stok_Parcalar", x => x.StokParcaId);
                });

            migrationBuilder.CreateTable(
                name: "Cihazlar",
                columns: table => new
                {
                    CihazId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CihazAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SeriNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HastaneId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cihazlar", x => x.CihazId);
                    table.ForeignKey(
                        name: "FK_Cihazlar_Hastaneler_HastaneId",
                        column: x => x.HastaneId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Parcalar",
                columns: table => new
                {
                    ParcaId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParcaNo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ParcaTanimi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HastaneId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parcalar", x => x.ParcaId);
                    table.ForeignKey(
                        name: "FK_Parcalar_Hastaneler_HastaneId",
                        column: x => x.HastaneId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId");
                });

            migrationBuilder.CreateTable(
                name: "Kullanicilar",
                columns: table => new
                {
                    KullaniciId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    Bakiye = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Isim = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Soyisim = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanicilar", x => x.KullaniciId);
                    table.ForeignKey(
                        name: "FK_Kullanicilar_Roller_RolId",
                        column: x => x.RolId,
                        principalTable: "Roller",
                        principalColumn: "RolId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Istekler",
                columns: table => new
                {
                    IstekId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ParcaId = table.Column<int>(type: "int", nullable: false),
                    IsteyenKullaniciId = table.Column<int>(type: "int", nullable: false),
                    HastaneId = table.Column<int>(type: "int", nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    CmsTicketNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FseStok = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Cost = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    GeldiMi = table.Column<bool>(type: "bit", nullable: false),
                    TarihSaat = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KargoAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GeldiKullaniciId = table.Column<int>(type: "int", nullable: true),
                    AksiyonId = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CihazId = table.Column<int>(type: "int", nullable: false),
                    FseKullaniciId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Istekler", x => x.IstekId);
                    table.ForeignKey(
                        name: "FK_Istekler_Aksiyonlar_AksiyonId",
                        column: x => x.AksiyonId,
                        principalTable: "Aksiyonlar",
                        principalColumn: "AksiyonId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Istekler_Cihazlar_CihazId",
                        column: x => x.CihazId,
                        principalTable: "Cihazlar",
                        principalColumn: "CihazId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Istekler_FseKullanicilar_FseKullaniciId",
                        column: x => x.FseKullaniciId,
                        principalTable: "FseKullanicilar",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Istekler_Hastaneler_HastaneId",
                        column: x => x.HastaneId,
                        principalTable: "Hastaneler",
                        principalColumn: "HastaneId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Istekler_Kullanicilar_GeldiKullaniciId",
                        column: x => x.GeldiKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Istekler_Kullanicilar_IsteyenKullaniciId",
                        column: x => x.IsteyenKullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Istekler_Parcalar_ParcaId",
                        column: x => x.ParcaId,
                        principalTable: "Parcalar",
                        principalColumn: "ParcaId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Kullanici_Stok",
                columns: table => new
                {
                    KullaniciStokId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KullaniciId = table.Column<int>(type: "int", nullable: true),
                    ParcaAdi = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    ParcaSeriNo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Adet = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kullanici_Stok", x => x.KullaniciStokId);
                    table.ForeignKey(
                        name: "FK_Kullanici_Stok_Kullanicilar_KullaniciId",
                        column: x => x.KullaniciId,
                        principalTable: "Kullanicilar",
                        principalColumn: "KullaniciId");
                });

            migrationBuilder.InsertData(
                table: "CertificateCounter",
                columns: new[] { "Id", "LastNumber" },
                values: new object[] { 1, 1206 });

            migrationBuilder.CreateIndex(
                name: "IX_Cihazlar_HastaneId",
                table: "Cihazlar",
                column: "HastaneId");

            migrationBuilder.CreateIndex(
                name: "IX_Istekler_AksiyonId",
                table: "Istekler",
                column: "AksiyonId");

            migrationBuilder.CreateIndex(
                name: "IX_Istekler_CihazId",
                table: "Istekler",
                column: "CihazId");

            migrationBuilder.CreateIndex(
                name: "IX_Istekler_FseKullaniciId",
                table: "Istekler",
                column: "FseKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Istekler_GeldiKullaniciId",
                table: "Istekler",
                column: "GeldiKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Istekler_HastaneId",
                table: "Istekler",
                column: "HastaneId");

            migrationBuilder.CreateIndex(
                name: "IX_Istekler_IsteyenKullaniciId",
                table: "Istekler",
                column: "IsteyenKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Istekler_ParcaId",
                table: "Istekler",
                column: "ParcaId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanici_Stok_KullaniciId",
                table: "Kullanici_Stok",
                column: "KullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_Kullanicilar_RolId",
                table: "Kullanicilar",
                column: "RolId");

            migrationBuilder.CreateIndex(
                name: "IX_Parcalar_HastaneId",
                table: "Parcalar",
                column: "HastaneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CertificateCounter");

            migrationBuilder.DropTable(
                name: "GecmisIstekler");

            migrationBuilder.DropTable(
                name: "Istekler");

            migrationBuilder.DropTable(
                name: "Kullanici_Stok");

            migrationBuilder.DropTable(
                name: "Stok_Parcalar");

            migrationBuilder.DropTable(
                name: "Aksiyonlar");

            migrationBuilder.DropTable(
                name: "Cihazlar");

            migrationBuilder.DropTable(
                name: "FseKullanicilar");

            migrationBuilder.DropTable(
                name: "Parcalar");

            migrationBuilder.DropTable(
                name: "Kullanicilar");

            migrationBuilder.DropTable(
                name: "Hastaneler");

            migrationBuilder.DropTable(
                name: "Roller");
        }
    }
}
