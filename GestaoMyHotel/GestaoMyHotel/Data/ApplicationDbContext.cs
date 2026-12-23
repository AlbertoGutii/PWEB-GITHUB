using GestaoMyHotel.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GestaoMyHotel.Data;

// Contexto principal da aplicação. Herda do Identity para manter utilizadores,
// palavras-passe, roles e sessões na mesma base de dados dos hotéis e reservas.
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    // Dados principais da plataforma.
    public DbSet<Hotel> Hoteis { get; set; }
    public DbSet<CategoriaAlojamento> CategoriasAlojamento { get; set; }
    public DbSet<Alojamento> Alojamentos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
    public DbSet<LinhaReserva> LinhasReserva { get; set; }

    // Mantém-se a morada associada ao perfil do utilizador.
    public DbSet<Morada> Moradas { get; set; }

    // DbSets antigos mantidos temporariamente para que os componentes CRUD herdados
    // continuem a compilar enquanto são substituídos pelas páginas de hotéis.
    // As entidades são ignoradas no modelo EF e não criam tabelas na base de dados MyHotels.
    public DbSet<AcaoEncomenda> AcoesEncomenda { get; set; }
    public DbSet<CarrinhoItem> CarrinhoItens { get; set; }
    public DbSet<Categoria> Categorias { get; set; }
    public DbSet<Encomenda> Encomendas { get; set; }
    public DbSet<Favorito> Favoritos { get; set; }
    public DbSet<LinhaEncomenda> LinhasEncomenda { get; set; }
    public DbSet<ModoEntrega> ModosEntrega { get; set; }
    public DbSet<Produto> Produtos { get; set; }

    // Regras e relações da base de dados.
    // Ficam aqui para serem aplicadas independentemente da página ou API que grava os dados.
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Configura primeiro as tabelas do ASP.NET Identity.
        base.OnModelCreating(builder);

        // Estes modelos pertenciam à antiga loja e já não fazem parte da base de dados.
        // São ignorados pelo EF Core; os DbSets acima existem apenas para manter
        // compatibilidade temporária com os componentes antigos ainda presentes no projeto.
        builder.Ignore<AcaoEncomenda>();
        builder.Ignore<CarrinhoItem>();
        builder.Ignore<Categoria>();
        builder.Ignore<Encomenda>();
        builder.Ignore<Favorito>();
        builder.Ignore<LinhaEncomenda>();
        builder.Ignore<ModoEntrega>();
        builder.Ignore<Produto>();

        // Não podem existir dois hotéis nem duas categorias com o mesmo nome.
        builder.Entity<Hotel>().HasIndex(h => h.Nome).IsUnique();
        builder.Entity<CategoriaAlojamento>().HasIndex(c => c.Nome).IsUnique();

        // O número de reserva identifica cada reserva de forma única.
        builder.Entity<Reserva>().HasIndex(r => r.Numero).IsUnique();

        // Cada alojamento pertence a um hotel e a uma categoria.
        // Restrict evita apagar um hotel/categoria que ainda tenha alojamentos associados.
        builder.Entity<Alojamento>()
            .HasOne(a => a.Hotel)
            .WithMany(h => h.Alojamentos)
            .HasForeignKey(a => a.HotelId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Alojamento>()
            .HasOne(a => a.Categoria)
            .WithMany(c => c.Alojamentos)
            .HasForeignKey(a => a.CategoriaAlojamentoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Uma reserva pertence a um cliente registado.
        // O histórico de reservas não deve desaparecer ao apagar um utilizador.
        builder.Entity<Reserva>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Cada reserva pode conter várias linhas; ao apagar a reserva,
        // as respetivas linhas também são apagadas.
        builder.Entity<LinhaReserva>()
            .HasOne(l => l.Reserva)
            .WithMany(r => r.Linhas)
            .HasForeignKey(l => l.ReservaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Um alojamento que já aparece numa reserva não pode ser apagado,
        // para preservar o histórico e os dados da reserva.
        builder.Entity<LinhaReserva>()
            .HasOne(l => l.Alojamento)
            .WithMany(a => a.LinhasReserva)
            .HasForeignKey(l => l.AlojamentoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Restrições verificadas diretamente pelo SQL Server.
        builder.Entity<Alojamento>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_Alojamentos_Preco", "[PrecoPorNoite] > 0");
            t.HasCheckConstraint("CK_Alojamentos_Capacidade", "[Capacidade] > 0");
            t.HasCheckConstraint("CK_Alojamentos_Quantidade", "[QuantidadeDisponivel] >= 0");
        });

        builder.Entity<Reserva>().ToTable(t =>
        {
            t.HasCheckConstraint("CK_Reservas_Datas", "[DataSaida] > [DataEntrada]");
            t.HasCheckConstraint("CK_Reservas_Total", "[Total] >= 0");
        });

        builder.Entity<LinhaReserva>().ToTable(t =>
            t.HasCheckConstraint("CK_LinhasReserva_Quantidade", "[Quantidade] > 0"));
    }
}
