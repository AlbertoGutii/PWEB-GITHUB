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

    // Regras e relações da base de dados.
    // Ficam aqui para serem aplicadas independentemente da página ou API que grava os dados.
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Configura primeiro as tabelas do ASP.NET Identity.
        base.OnModelCreating(builder);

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
