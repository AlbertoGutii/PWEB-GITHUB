using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoMyHotel.Data.Migrations
{
    /// <inheritdoc />
    public partial class ImagensHotelAlojamento : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "Imagem",
                table: "Hoteis",
                type: "varbinary(max)",
                nullable: true);

            migrationBuilder.AddColumn<byte[]>(
                name: "Imagem",
                table: "Alojamentos",
                type: "varbinary(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Imagem",
                table: "Hoteis");

            migrationBuilder.DropColumn(
                name: "Imagem",
                table: "Alojamentos");
        }
    }
}
