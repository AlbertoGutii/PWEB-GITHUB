using GestaoMyHotel.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoMyHotel.Data.Migrations
{
    // Migração que transforma a base de dados da antiga loja na base de dados MyHotels.
    // Mantém as tabelas do ASP.NET Identity e da tabela Moradas, mas substitui
    // as tabelas específicas da loja pelas tabelas de hotéis e reservas.
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261223120000_MyHotels")]
    public partial class MyHotels : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Primeiro removemos as tabelas antigas que dependem de outras tabelas.
            // A base de dados passa a deixar de guardar carrinhos e encomendas da loja.
            migrationBuilder.DropTable(name: "AcoesEncomenda");
            migrationBuilder.DropTable(name: "LinhasEncomenda");
            migrationBuilder.DropTable(name: "CarrinhoItens");
            migrationBuilder.DropTable(name: "Favoritos");
            migrationBuilder.DropTable(name: "Encomendas");
            migrationBuilder.DropTable(name: "Produtos");
            migrationBuilder.DropTable(name: "Categorias");
            migrationBuilder.DropTable(name: "ModosEntrega");

            // Categorias usadas para organizar os alojamentos nos carrosséis da página.
            migrationBuilder.CreateTable(
                name: "CategoriasAlojamento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Ordem = table.Column<int>(type: "int", nullable: false),
                    Ativa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_CategoriasAlojamento", x => x.Id));

            // Cada hotel pode ter vários alojamentos.
            migrationBuilder.CreateTable(
                name: "Hoteis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Localidade = table.Column<string>(type: "nvarchar(180)", maxLength: 180, nullable: false),
                    Morada = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    UrlImagem = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table => table.PrimaryKey("PK_Hoteis", x => x.Id));

            // Um alojamento pertence a um hotel e a uma categoria.
            migrationBuilder.CreateTable(
                name: "Alojamentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Descricao = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    PrecoPorNoite = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Capacidade = table.Column<int>(type: "int", nullable: false),
                    QuantidadeDisponivel = table.Column<int>(type: "int", nullable: false),
                    DisponivelParaReserva = table.Column<bool>(type: "bit", nullable: false),
                    EmDestaque = table.Column<bool>(type: "bit", nullable: false),
                    UrlImagem = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    HotelId = table.Column<int>(type: "int", nullable: false),
                    CategoriaAlojamentoId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alojamentos", x => x.Id);
                    table.ForeignKey("FK_Alojamentos_CategoriasAlojamento_CategoriaAlojamentoId",
                        x => x.CategoriaAlojamentoId, "CategoriasAlojamento", "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_Alojamentos_Hoteis_HotelId",
                        x => x.HotelId, "Hoteis", "Id", onDelete: ReferentialAction.Restrict);
                    table.CheckConstraint("CK_Alojamentos_Preco", "[PrecoPorNoite] > 0");
                    table.CheckConstraint("CK_Alojamentos_Capacidade", "[Capacidade] > 0");
                    table.CheckConstraint("CK_Alojamentos_Quantidade", "[QuantidadeDisponivel] >= 0");
                });

            // Uma reserva pertence a um cliente e pode ter várias linhas de alojamento.
            migrationBuilder.CreateTable(
                name: "Reservas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(24)", maxLength: 24, nullable: false),
                    ClienteId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    DataCriacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataEntrada = table.Column<DateOnly>(type: "date", nullable: false),
                    DataSaida = table.Column<DateOnly>(type: "date", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ReferenciaPagamento = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: true),
                    NomeCliente = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    EmailCliente = table.Column<string>(type: "nvarchar(256)", maxLength: 256, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reservas", x => x.Id);
                    table.ForeignKey("FK_Reservas_AspNetUsers_ClienteId",
                        x => x.ClienteId, "AspNetUsers", "Id", onDelete: ReferentialAction.Restrict);
                    table.CheckConstraint("CK_Reservas_Datas", "[DataSaida] > [DataEntrada]");
                    table.CheckConstraint("CK_Reservas_Total", "[Total] >= 0");
                });

            // A linha guarda uma cópia do nome e do preço para preservar o histórico
            // mesmo que o alojamento seja alterado mais tarde.
            migrationBuilder.CreateTable(
                name: "LinhasReserva",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ReservaId = table.Column<int>(type: "int", nullable: false),
                    AlojamentoId = table.Column<int>(type: "int", nullable: false),
                    Quantidade = table.Column<int>(type: "int", nullable: false),
                    PrecoPorNoite = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    NomeAlojamento = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    NomeHotel = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    NomeCategoria = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LinhasReserva", x => x.Id);
                    table.ForeignKey("FK_LinhasReserva_Alojamentos_AlojamentoId",
                        x => x.AlojamentoId, "Alojamentos", "Id", onDelete: ReferentialAction.Restrict);
                    table.ForeignKey("FK_LinhasReserva_Reservas_ReservaId",
                        x => x.ReservaId, "Reservas", "Id", onDelete: ReferentialAction.Cascade);
                    table.CheckConstraint("CK_LinhasReserva_Quantidade", "[Quantidade] > 0");
                });

            // Índices para pesquisas rápidas e para impedir nomes/números repetidos.
            migrationBuilder.CreateIndex("IX_CategoriasAlojamento_Nome", "CategoriasAlojamento", "Nome", unique: true);
            migrationBuilder.CreateIndex("IX_Hoteis_Nome", "Hoteis", "Nome", unique: true);
            migrationBuilder.CreateIndex("IX_Alojamentos_HotelId", "Alojamentos", "HotelId");
            migrationBuilder.CreateIndex("IX_Alojamentos_CategoriaAlojamentoId", "Alojamentos", "CategoriaAlojamentoId");
            migrationBuilder.CreateIndex("IX_Reservas_ClienteId", "Reservas", "ClienteId");
            migrationBuilder.CreateIndex("IX_Reservas_Numero", "Reservas", "Numero", unique: true);
            migrationBuilder.CreateIndex("IX_LinhasReserva_ReservaId", "LinhasReserva", "ReservaId");
            migrationBuilder.CreateIndex("IX_LinhasReserva_AlojamentoId", "LinhasReserva", "AlojamentoId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Recria as tabelas antigas da loja não faz parte do rollback desta migração.
            // O rollback remove apenas as tabelas do domínio MyHotels.
            migrationBuilder.DropTable(name: "LinhasReserva");
            migrationBuilder.DropTable(name: "Alojamentos");
            migrationBuilder.DropTable(name: "Reservas");
            migrationBuilder.DropTable(name: "CategoriasAlojamento");
            migrationBuilder.DropTable(name: "Hoteis");
        }
    }
}