using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AfetYardımPlatformu.Migrations
{
    /// <inheritdoc />
    public partial class GonulluFullDetay : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FotoUrl",
                table: "Gonulluler");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FotoUrl",
                table: "Gonulluler",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
