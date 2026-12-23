using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Data;

// Contexto da API. Utiliza a mesma base de dados que a aplicação de gestão.
// As migrations são mantidas apenas no projeto GestaoMyHotel.
public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<ApplicationUser>(options)
{
    // Tabelas do domínio MyHotels.
    public DbSet<Morada> Moradas { get; set; }
    public DbSet<Hotel> Hoteis { get; set; }
    public DbSet<CategoriaAlojamento> CategoriasAlojamento { get; set; }
    public DbSet<Alojamento> Alojamentos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
    public DbSet<LinhaReserva> LinhasReserva { get; set; }

    // Configura as relações da mesma forma que o contexto da aplicação de gestão.
    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Mantém as tabelas e relações do ASP.NET Identity.
        base.OnModelCreating(builder);

        // Os nomes dos hotéis e das categorias são únicos.
        builder.Entity<Hotel>().HasIndex(h => h.Nome).IsUnique();
        builder.Entity<CategoriaAlojamento>().HasIndex(c => c.Nome).IsUnique();
        builder.Entity<Reserva>().HasIndex(r => r.Numero).IsUnique();

        // Cada alojamento pertence a um hotel e a uma categoria.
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

        // A reserva fica associada ao utilizador que a efetuou.
        builder.Entity<Reserva>()
            .HasOne<ApplicationUser>()
            .WithMany()
            .HasForeignKey(r => r.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Uma reserva contém uma ou várias linhas de alojamento.
        builder.Entity<LinhaReserva>()
            .HasOne(l => l.Reserva)
            .WithMany(r => r.Linhas)
            .HasForeignKey(l => l.ReservaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Mantém o alojamento enquanto existir no histórico de uma reserva.
        builder.Entity<LinhaReserva>()
            .HasOne(l => l.Alojamento)
            .WithMany(a => a.LinhasReserva)
            .HasForeignKey(l => l.AlojamentoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Restrições para impedir dados inválidos diretamente no SQL Server.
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
