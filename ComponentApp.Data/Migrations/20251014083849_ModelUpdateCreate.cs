using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class ModelUpdateCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Servisler_Kullanicilar_KayitYapanKullaniciKullaniciId",
                table: "Servisler");

            migrationBuilder.DropColumn(
                name: "CagriNedeni",
                table: "Servisler");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Servisler");

            migrationBuilder.RenameColumn(
                name: "Personel",
                table: "Servisler",
                newName: "ProblemAciklamaId");

            migrationBuilder.RenameColumn(
                name: "LabPersonel",
                table: "Servisler",
                newName: "PersonelId");

            migrationBuilder.RenameColumn(
                name: "KayitYapanKullaniciKullaniciId",
                table: "Servisler",
                newName: "LabPersonelId");

            migrationBuilder.RenameColumn(
                name: "KaydiYapan",
                table: "Servisler",
                newName: "KaydiYapanId");

            migrationBuilder.RenameColumn(
                name: "Kapatan",
                table: "Servisler",
                newName: "KapatanId");

            migrationBuilder.RenameColumn(
                name: "Birim",
                table: "Servisler",
                newName: "DurumId");

            migrationBuilder.RenameColumn(
                name: "AcanPersonel",
                table: "Servisler",
                newName: "CagriNedeniId");

            migrationBuilder.RenameIndex(
                name: "IX_Servisler_KayitYapanKullaniciKullaniciId",
                table: "Servisler",
                newName: "IX_Servisler_LabPersonelId");

            migrationBuilder.AddColumn<int>(
                name: "ServisId",
                table: "YedekParcalar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "ServisMudahaleleri",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CalismaBaslangic",
                table: "ServisMudahaleleri",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "CalismaBitis",
                table: "ServisMudahaleleri",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SeyahatBaslangic",
                table: "ServisMudahaleleri",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SeyahatBitis",
                table: "ServisMudahaleleri",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_YedekParcalar_ServisId",
                table: "YedekParcalar",
                column: "ServisId");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_CagriNedeniId",
                table: "Servisler",
                column: "CagriNedeniId");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_DurumId",
                table: "Servisler",
                column: "DurumId");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_KapatanId",
                table: "Servisler",
                column: "KapatanId");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_KaydiYapanId",
                table: "Servisler",
                column: "KaydiYapanId");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_PersonelId",
                table: "Servisler",
                column: "PersonelId");

            migrationBuilder.CreateIndex(
                name: "IX_Servisler_ProblemAciklamaId",
                table: "Servisler",
                column: "ProblemAciklamaId");

            migrationBuilder.AddForeignKey(
                name: "FK_Servisler_CagriNedenleri_CagriNedeniId",
                table: "Servisler",
                column: "CagriNedeniId",
                principalTable: "CagriNedenleri",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Servisler_Durumlar_DurumId",
                table: "Servisler",
                column: "DurumId",
                principalTable: "Durumlar",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Servisler_Kullanicilar_KapatanId",
                table: "Servisler",
                column: "KapatanId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Servisler_Kullanicilar_KaydiYapanId",
                table: "Servisler",
                column: "KaydiYapanId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Servisler_Kullanicilar_LabPersonelId",
                table: "Servisler",
                column: "LabPersonelId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Servisler_Kullanicilar_PersonelId",
                table: "Servisler",
                column: "PersonelId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Servisler_ProblemAciklamalari_ProblemAciklamaId",
                table: "Servisler",
                column: "ProblemAciklamaId",
                principalTable: "ProblemAciklamalari",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_YedekParcalar_Servisler_ServisId",
                table: "YedekParcalar",
                column: "ServisId",
                principalTable: "Servisler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Servisler_CagriNedenleri_CagriNedeniId",
                table: "Servisler");

            migrationBuilder.DropForeignKey(
                name: "FK_Servisler_Durumlar_DurumId",
                table: "Servisler");

            migrationBuilder.DropForeignKey(
                name: "FK_Servisler_Kullanicilar_KapatanId",
                table: "Servisler");

            migrationBuilder.DropForeignKey(
                name: "FK_Servisler_Kullanicilar_KaydiYapanId",
                table: "Servisler");

            migrationBuilder.DropForeignKey(
                name: "FK_Servisler_Kullanicilar_LabPersonelId",
                table: "Servisler");

            migrationBuilder.DropForeignKey(
                name: "FK_Servisler_Kullanicilar_PersonelId",
                table: "Servisler");

            migrationBuilder.DropForeignKey(
                name: "FK_Servisler_ProblemAciklamalari_ProblemAciklamaId",
                table: "Servisler");

            migrationBuilder.DropForeignKey(
                name: "FK_YedekParcalar_Servisler_ServisId",
                table: "YedekParcalar");

            migrationBuilder.DropIndex(
                name: "IX_YedekParcalar_ServisId",
                table: "YedekParcalar");

            migrationBuilder.DropIndex(
                name: "IX_Servisler_CagriNedeniId",
                table: "Servisler");

            migrationBuilder.DropIndex(
                name: "IX_Servisler_DurumId",
                table: "Servisler");

            migrationBuilder.DropIndex(
                name: "IX_Servisler_KapatanId",
                table: "Servisler");

            migrationBuilder.DropIndex(
                name: "IX_Servisler_KaydiYapanId",
                table: "Servisler");

            migrationBuilder.DropIndex(
                name: "IX_Servisler_PersonelId",
                table: "Servisler");

            migrationBuilder.DropIndex(
                name: "IX_Servisler_ProblemAciklamaId",
                table: "Servisler");

            migrationBuilder.DropColumn(
                name: "ServisId",
                table: "YedekParcalar");

            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "ServisMudahaleleri");

            migrationBuilder.DropColumn(
                name: "CalismaBaslangic",
                table: "ServisMudahaleleri");

            migrationBuilder.DropColumn(
                name: "CalismaBitis",
                table: "ServisMudahaleleri");

            migrationBuilder.DropColumn(
                name: "SeyahatBaslangic",
                table: "ServisMudahaleleri");

            migrationBuilder.DropColumn(
                name: "SeyahatBitis",
                table: "ServisMudahaleleri");

            migrationBuilder.RenameColumn(
                name: "ProblemAciklamaId",
                table: "Servisler",
                newName: "Personel");

            migrationBuilder.RenameColumn(
                name: "PersonelId",
                table: "Servisler",
                newName: "LabPersonel");

            migrationBuilder.RenameColumn(
                name: "LabPersonelId",
                table: "Servisler",
                newName: "KayitYapanKullaniciKullaniciId");

            migrationBuilder.RenameColumn(
                name: "KaydiYapanId",
                table: "Servisler",
                newName: "KaydiYapan");

            migrationBuilder.RenameColumn(
                name: "KapatanId",
                table: "Servisler",
                newName: "Kapatan");

            migrationBuilder.RenameColumn(
                name: "DurumId",
                table: "Servisler",
                newName: "Birim");

            migrationBuilder.RenameColumn(
                name: "CagriNedeniId",
                table: "Servisler",
                newName: "AcanPersonel");

            migrationBuilder.RenameIndex(
                name: "IX_Servisler_LabPersonelId",
                table: "Servisler",
                newName: "IX_Servisler_KayitYapanKullaniciKullaniciId");

            migrationBuilder.AddColumn<string>(
                name: "CagriNedeni",
                table: "Servisler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Durum",
                table: "Servisler",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Servisler_Kullanicilar_KayitYapanKullaniciKullaniciId",
                table: "Servisler",
                column: "KayitYapanKullaniciKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");
        }
    }
}
