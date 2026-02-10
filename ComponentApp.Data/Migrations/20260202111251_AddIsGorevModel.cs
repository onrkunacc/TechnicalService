using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddIsGorevModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IsTakvimGorevleri_Kullanicilar_AtananKullaniciId",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropForeignKey(
                name: "FK_IsTakvimGorevleri_Kullanicilar_OlusturanKullaniciId",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropForeignKey(
                name: "FK_IsTakvimGorevleri_Servisler_ServisId",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropIndex(
                name: "IX_IsTakvimGorevleri_AtananKullaniciId",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropIndex(
                name: "IX_IsTakvimGorevleri_OlusturanKullaniciId",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropIndex(
                name: "IX_IsTakvimGorevleri_ServisId",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropColumn(
                name: "CreatedAt",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropColumn(
                name: "Durum",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropColumn(
                name: "ServisId",
                table: "IsTakvimGorevleri");

            migrationBuilder.RenameColumn(
                name: "UpdatedAt",
                table: "IsTakvimGorevleri",
                newName: "OlusturmaTarihi");

            migrationBuilder.AddColumn<string>(
                name: "OlusturanKullaniciAdSoyad",
                table: "IsTakvimGorevleri",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "SonTarih",
                table: "IsTakvimGorevleri",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "TamamlandiMi",
                table: "IsTakvimGorevleri",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "OlusturanKullaniciAdSoyad",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropColumn(
                name: "SonTarih",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropColumn(
                name: "TamamlandiMi",
                table: "IsTakvimGorevleri");

            migrationBuilder.RenameColumn(
                name: "OlusturmaTarihi",
                table: "IsTakvimGorevleri",
                newName: "UpdatedAt");

            migrationBuilder.AddColumn<DateTime>(
                name: "CreatedAt",
                table: "IsTakvimGorevleri",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<byte>(
                name: "Durum",
                table: "IsTakvimGorevleri",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<int>(
                name: "ServisId",
                table: "IsTakvimGorevleri",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_IsTakvimGorevleri_AtananKullaniciId",
                table: "IsTakvimGorevleri",
                column: "AtananKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_IsTakvimGorevleri_OlusturanKullaniciId",
                table: "IsTakvimGorevleri",
                column: "OlusturanKullaniciId");

            migrationBuilder.CreateIndex(
                name: "IX_IsTakvimGorevleri_ServisId",
                table: "IsTakvimGorevleri",
                column: "ServisId");

            migrationBuilder.AddForeignKey(
                name: "FK_IsTakvimGorevleri_Kullanicilar_AtananKullaniciId",
                table: "IsTakvimGorevleri",
                column: "AtananKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_IsTakvimGorevleri_Kullanicilar_OlusturanKullaniciId",
                table: "IsTakvimGorevleri",
                column: "OlusturanKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_IsTakvimGorevleri_Servisler_ServisId",
                table: "IsTakvimGorevleri",
                column: "ServisId",
                principalTable: "Servisler",
                principalColumn: "Id");
        }
    }
}
