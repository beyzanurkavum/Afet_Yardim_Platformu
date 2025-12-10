using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AfetYardımPlatformu.Migrations
{
    /// <inheritdoc />
    public partial class GonulluTcKimlikNoEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gonulluler_Kullanicilar_KullaniciId",
                table: "Gonulluler");

            migrationBuilder.RenameColumn(
                name: "Uzmanlik",
                table: "Gonulluler",
                newName: "Yetkinlikler");

            migrationBuilder.RenameColumn(
                name: "MusaitMi",
                table: "Gonulluler",
                newName: "Deneyim");

            migrationBuilder.AlterColumn<int>(
                name: "KullaniciId",
                table: "Gonulluler",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Aciklama",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "AdSoyad",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Adres",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "DogumTarihi",
                table: "Gonulluler",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "FotoUrl",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Ilce",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MusaitGunler",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MusaitSaat",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Sehir",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "TcKimlikNo",
                table: "Gonulluler",
                type: "nvarchar(11)",
                maxLength: 11,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddForeignKey(
                name: "FK_Gonulluler_Kullanicilar_KullaniciId",
                table: "Gonulluler",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gonulluler_Kullanicilar_KullaniciId",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "Aciklama",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "AdSoyad",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "Adres",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "DogumTarihi",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "FotoUrl",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "Ilce",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "MusaitGunler",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "MusaitSaat",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "Sehir",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "TcKimlikNo",
                table: "Gonulluler");

            migrationBuilder.RenameColumn(
                name: "Yetkinlikler",
                table: "Gonulluler",
                newName: "Uzmanlik");

            migrationBuilder.RenameColumn(
                name: "Deneyim",
                table: "Gonulluler",
                newName: "MusaitMi");

            migrationBuilder.AlterColumn<int>(
                name: "KullaniciId",
                table: "Gonulluler",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Gonulluler_Kullanicilar_KullaniciId",
                table: "Gonulluler",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
