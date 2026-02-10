using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddCihazExtraColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AtananKullaniciId",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropColumn(
                name: "OlusturanKullaniciAdSoyad",
                table: "IsTakvimGorevleri");

            migrationBuilder.AlterColumn<string>(
                name: "Baslik",
                table: "IsTakvimGorevleri",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "City",
                table: "Cihazlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Employment",
                table: "Cihazlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ImportDate",
                table: "Cihazlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "InstallDate",
                table: "Cihazlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsRefurb",
                table: "Cihazlar",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "ManufactureDate",
                table: "Cihazlar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ModuleType",
                table: "Cihazlar",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_IsTakvimGorevleri_OlusturanKullaniciId",
                table: "IsTakvimGorevleri",
                column: "OlusturanKullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_IsTakvimGorevleri_Kullanicilar_OlusturanKullaniciId",
                table: "IsTakvimGorevleri",
                column: "OlusturanKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_IsTakvimGorevleri_Kullanicilar_OlusturanKullaniciId",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropIndex(
                name: "IX_IsTakvimGorevleri_OlusturanKullaniciId",
                table: "IsTakvimGorevleri");

            migrationBuilder.DropColumn(
                name: "City",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "Employment",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "ImportDate",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "InstallDate",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "IsRefurb",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "ManufactureDate",
                table: "Cihazlar");

            migrationBuilder.DropColumn(
                name: "ModuleType",
                table: "Cihazlar");

            migrationBuilder.AlterColumn<string>(
                name: "Baslik",
                table: "IsTakvimGorevleri",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(200)",
                oldMaxLength: 200);

            migrationBuilder.AddColumn<int>(
                name: "AtananKullaniciId",
                table: "IsTakvimGorevleri",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "OlusturanKullaniciAdSoyad",
                table: "IsTakvimGorevleri",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
