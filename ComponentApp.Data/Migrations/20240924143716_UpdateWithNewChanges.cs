using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ComponentApp.Data.Migrations
{
    /// <inheritdoc />
    public partial class UpdateWithNewChanges : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Aksiyonlar_Kullanicilar_KullaniciId",
                table: "Aksiyonlar");

            migrationBuilder.DropForeignKey(
                name: "FK_Istekler_Aksiyonlar_AksiyonId",
                table: "Istekler");

            migrationBuilder.DropForeignKey(
                name: "FK_Istekler_Hastaneler_HastaneId",
                table: "Istekler");

            migrationBuilder.DropForeignKey(
                name: "FK_Istekler_Kullanicilar_IsteyenKullaniciId",
                table: "Istekler");

            migrationBuilder.DropForeignKey(
                name: "FK_Parcalar_Hastaneler_HastaneId",
                table: "Parcalar");

            migrationBuilder.DropForeignKey(
                name: "FK_Parcalar_Kullanicilar_GeldiKullaniciId",
                table: "Parcalar");

            migrationBuilder.DropIndex(
                name: "IX_Aksiyonlar_KullaniciId",
                table: "Aksiyonlar");

            migrationBuilder.DropColumn(
                name: "Adet",
                table: "Parcalar");

            migrationBuilder.DropColumn(
                name: "CmsTicketNo",
                table: "Parcalar");

            migrationBuilder.DropColumn(
                name: "Cost",
                table: "Parcalar");

            migrationBuilder.DropColumn(
                name: "FseStok",
                table: "Parcalar");

            migrationBuilder.DropColumn(
                name: "GeldiMi",
                table: "Parcalar");

            migrationBuilder.DropColumn(
                name: "GeldigiTarih",
                table: "Parcalar");

            migrationBuilder.DropColumn(
                name: "KargoAdi",
                table: "Parcalar");

            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "Istekler");

            migrationBuilder.DropColumn(
                name: "KullaniciId",
                table: "Aksiyonlar");

            migrationBuilder.RenameColumn(
                name: "GeldiKullaniciId",
                table: "Parcalar",
                newName: "CihazId1");

            migrationBuilder.RenameIndex(
                name: "IX_Parcalar_GeldiKullaniciId",
                table: "Parcalar",
                newName: "IX_Parcalar_CihazId1");

            migrationBuilder.AlterColumn<string>(
                name: "ParcaTanimi",
                table: "Parcalar",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "ParcaNo",
                table: "Parcalar",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<int>(
                name: "HastaneId",
                table: "Parcalar",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TarihSaat",
                table: "Istekler",
                type: "datetime2",
                nullable: true,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<decimal>(
                name: "Cost",
                table: "Istekler",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<int>(
                name: "GeldiKullaniciId",
                table: "Istekler",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "GeldiMi",
                table: "Istekler",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "AksiyonTanimi",
                table: "Aksiyonlar",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.CreateIndex(
                name: "IX_Istekler_GeldiKullaniciId",
                table: "Istekler",
                column: "GeldiKullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Istekler_Aksiyonlar_AksiyonId",
                table: "Istekler",
                column: "AksiyonId",
                principalTable: "Aksiyonlar",
                principalColumn: "AksiyonId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Istekler_Hastaneler_HastaneId",
                table: "Istekler",
                column: "HastaneId",
                principalTable: "Hastaneler",
                principalColumn: "HastaneId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Istekler_Kullanicilar_GeldiKullaniciId",
                table: "Istekler",
                column: "GeldiKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_Istekler_Kullanicilar_IsteyenKullaniciId",
                table: "Istekler",
                column: "IsteyenKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Parcalar_Cihazlar_CihazId1",
                table: "Parcalar",
                column: "CihazId1",
                principalTable: "Cihazlar",
                principalColumn: "CihazId");

            migrationBuilder.AddForeignKey(
                name: "FK_Parcalar_Hastaneler_HastaneId",
                table: "Parcalar",
                column: "HastaneId",
                principalTable: "Hastaneler",
                principalColumn: "HastaneId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Istekler_Aksiyonlar_AksiyonId",
                table: "Istekler");

            migrationBuilder.DropForeignKey(
                name: "FK_Istekler_Hastaneler_HastaneId",
                table: "Istekler");

            migrationBuilder.DropForeignKey(
                name: "FK_Istekler_Kullanicilar_GeldiKullaniciId",
                table: "Istekler");

            migrationBuilder.DropForeignKey(
                name: "FK_Istekler_Kullanicilar_IsteyenKullaniciId",
                table: "Istekler");

            migrationBuilder.DropForeignKey(
                name: "FK_Parcalar_Cihazlar_CihazId1",
                table: "Parcalar");

            migrationBuilder.DropForeignKey(
                name: "FK_Parcalar_Hastaneler_HastaneId",
                table: "Parcalar");

            migrationBuilder.DropIndex(
                name: "IX_Istekler_GeldiKullaniciId",
                table: "Istekler");

            migrationBuilder.DropColumn(
                name: "Cost",
                table: "Istekler");

            migrationBuilder.DropColumn(
                name: "GeldiKullaniciId",
                table: "Istekler");

            migrationBuilder.DropColumn(
                name: "GeldiMi",
                table: "Istekler");

            migrationBuilder.RenameColumn(
                name: "CihazId1",
                table: "Parcalar",
                newName: "GeldiKullaniciId");

            migrationBuilder.RenameIndex(
                name: "IX_Parcalar_CihazId1",
                table: "Parcalar",
                newName: "IX_Parcalar_GeldiKullaniciId");

            migrationBuilder.AlterColumn<string>(
                name: "ParcaTanimi",
                table: "Parcalar",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "ParcaNo",
                table: "Parcalar",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<int>(
                name: "HastaneId",
                table: "Parcalar",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "Adet",
                table: "Parcalar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "CmsTicketNo",
                table: "Parcalar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<decimal>(
                name: "Cost",
                table: "Parcalar",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "FseStok",
                table: "Parcalar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<bool>(
                name: "GeldiMi",
                table: "Parcalar",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<DateTime>(
                name: "GeldigiTarih",
                table: "Parcalar",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "KargoAdi",
                table: "Parcalar",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "TarihSaat",
                table: "Istekler",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified),
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "Istekler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "AksiyonTanimi",
                table: "Aksiyonlar",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AddColumn<int>(
                name: "KullaniciId",
                table: "Aksiyonlar",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Aksiyonlar_KullaniciId",
                table: "Aksiyonlar",
                column: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Aksiyonlar_Kullanicilar_KullaniciId",
                table: "Aksiyonlar",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Istekler_Aksiyonlar_AksiyonId",
                table: "Istekler",
                column: "AksiyonId",
                principalTable: "Aksiyonlar",
                principalColumn: "AksiyonId");

            migrationBuilder.AddForeignKey(
                name: "FK_Istekler_Hastaneler_HastaneId",
                table: "Istekler",
                column: "HastaneId",
                principalTable: "Hastaneler",
                principalColumn: "HastaneId");

            migrationBuilder.AddForeignKey(
                name: "FK_Istekler_Kullanicilar_IsteyenKullaniciId",
                table: "Istekler",
                column: "IsteyenKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");

            migrationBuilder.AddForeignKey(
                name: "FK_Parcalar_Hastaneler_HastaneId",
                table: "Parcalar",
                column: "HastaneId",
                principalTable: "Hastaneler",
                principalColumn: "HastaneId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Parcalar_Kullanicilar_GeldiKullaniciId",
                table: "Parcalar",
                column: "GeldiKullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "KullaniciId");
        }
    }
}
