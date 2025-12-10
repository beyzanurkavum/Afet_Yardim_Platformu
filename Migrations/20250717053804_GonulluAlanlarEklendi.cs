using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AfetYardımPlatformu.Migrations
{
    /// <inheritdoc />
    public partial class GonulluAlanlarEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UzmanlikAlani",
                table: "Gonulluler");

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Talepler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Telefon",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Uzmanlik",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Telefon",
                table: "Gonulluler");

            migrationBuilder.DropColumn(
                name: "Uzmanlik",
                table: "Gonulluler");

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Talepler",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AddColumn<string>(
                name: "UzmanlikAlani",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: true);
        }
    }
}
