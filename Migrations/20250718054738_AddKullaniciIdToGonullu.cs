using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AfetYardımPlatformu.Migrations
{
    /// <inheritdoc />
    public partial class AddKullaniciIdToGonullu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gonulluler_Kullanicilar_KullaniciId",
                table: "Gonulluler");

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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Gonulluler_Kullanicilar_KullaniciId",
                table: "Gonulluler");

            migrationBuilder.AlterColumn<int>(
                name: "KullaniciId",
                table: "Gonulluler",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_Gonulluler_Kullanicilar_KullaniciId",
                table: "Gonulluler",
                column: "KullaniciId",
                principalTable: "Kullanicilar",
                principalColumn: "Id");
        }
    }
}
