using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace stok_takip.Migrations
{
    /// <inheritdoc />
    public partial class KritikSeviyeEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "KritikSeviye",
                table: "Urunler",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "KritikSeviye",
                table: "Urunler");
        }
    }
}
