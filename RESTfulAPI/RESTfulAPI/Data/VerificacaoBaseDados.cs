using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Autenticacao;

namespace RESTfulAPI.Data;

// Verifica a ligação e as tabelas principais antes de a API começar a aceitar pedidos.
public static class VerificacaoBaseDados
{
    /// <summary>Valida a ligação, o esquema partilhado e os dados essenciais antes de iniciar a API.</summary>
    public static async Task<bool> ExecutarAsync(WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>()
            .CreateLogger("RESTfulAPI.BaseDados");

        var cs = new SqlConnectionStringBuilder(db.Database.GetConnectionString());
        var onde = $"servidor '{cs.DataSource}', base de dados '{cs.InitialCatalog}'";

        // 1. Confirma que o SQL Server e a base de dados respondem.
        try
        {
            await db.Database.OpenConnectionAsync();
            await db.Database.CloseConnectionAsync();
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex,
                "A API não arrancou: não foi possível ligar à base de dados ({Onde}). " +
                "Confirme a connection string 'DefaultConnection' do appsettings.json.", onde);
            return false;
        }

        // 2. Confirma que as tabelas e colunas do domínio MyHotels existem.
        // As migrations são aplicadas no projeto GestaoMyHotel.
        try
        {
            await db.Users.AsNoTracking().OrderBy(u => u.Id).FirstOrDefaultAsync();
            await db.Roles.AsNoTracking().OrderBy(r => r.Id).FirstOrDefaultAsync();
            await db.UserTokens.AsNoTracking().OrderBy(t => t.UserId).FirstOrDefaultAsync();
            await db.Moradas.AsNoTracking().OrderBy(m => m.Id).FirstOrDefaultAsync();
            await db.Hoteis.AsNoTracking().OrderBy(h => h.Id).FirstOrDefaultAsync();
            await db.CategoriasAlojamento.AsNoTracking().OrderBy(c => c.Id).FirstOrDefaultAsync();
            await db.Alojamentos.AsNoTracking().OrderBy(a => a.Id).FirstOrDefaultAsync();
            await db.Reservas.AsNoTracking().OrderBy(r => r.Id).FirstOrDefaultAsync();
            await db.LinhasReserva.AsNoTracking().OrderBy(l => l.Id).FirstOrDefaultAsync();

            // O registo de contas precisa do role Cliente, criado pelo projeto de gestão.
            if (!await db.Roles.AnyAsync(r => r.Name == Perfis.Cliente))
            {
                logger.LogCritical("A API não arrancou: o role '{Role}' não existe na base de dados ({Onde}). " +
                    "Inicie primeiro o projeto GestaoMyHotel para criar os perfis.", Perfis.Cliente, onde);
                return false;
            }
        }
        catch (Exception ex)
        {
            logger.LogCritical(ex,
                "A API não arrancou: a base de dados ({Onde}) não contém todas as tabelas ou colunas esperadas por MyHotels. " +
                "Aplique as migrations no projeto GestaoMyHotel e confirme que os modelos dos dois projetos estão sincronizados.", onde);
            return false;
        }

        logger.LogInformation("Base de dados MyHotels verificada ({Onde}).", onde);
        return true;
    }
}
