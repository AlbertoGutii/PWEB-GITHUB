using GestaoMyHotel.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoMyHotel.Data.Migrations
{
    // Regista a data da simulação de expedição dos documentos de cada reserva.
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261227150000_DocumentosReserva")]
    public partial class DocumentosReserva : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "DataExpedicaoDocumentos",
                table: "Reservas",
                type: "datetime2",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DataExpedicaoDocumentos",
                table: "Reservas");
        }
    }
}
