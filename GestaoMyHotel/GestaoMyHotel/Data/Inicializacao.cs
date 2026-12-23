using GestaoMyHotel.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace GestaoMyHotel.Data;

// Cria os dados sem os quais a aplicação não se consegue usar:
// os três roles e um utilizador administrador.
// A classe é static: não guarda dados nem se criam objetos dela. Serve só para
// arrumar o método abaixo, que o Program.cs chama em cada arranque da aplicação.
public static class Inicializacao
{
    // Recebe os dois serviços do Identity que gerem utilizadores e roles.
    // Não os cria: é o Program.cs, que chama este método, que os entrega.
    // É async porque cada operação vai à base de dados; o await liberta a thread
    // enquanto se espera pela resposta.
    public static async Task CriaDadosIniciais(UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        // Os roles por omissão: os três perfis de utilizador da aplicação.
        // Perfis definidos para a plataforma: administração, funcionários e clientes.\n        string[] roles = ["Admin", "Funcionario", "Cliente"];

        foreach (var role in roles)
        {
            // Só cria o role se ainda não existir. Este método corre em todos
            // os arranques e não pode criar os mesmos dados duas vezes.
            if (!await roleManager.RoleExistsAsync(role))
            {
                IdentityRole roleRole = new IdentityRole(role);
                await roleManager.CreateAsync(roleRole);
            }
        }

        // O utilizador por omissão: o administrador.
        // Aqui é só um objeto em memória; ainda nada foi gravado.
        var defaultUser = new ApplicationUser
        {
            UserName = "admin@localhost.com",
            Email = "admin@localhost.com",
            Nome = "Administrador",
            Apelido = "Local",
            // Extra da ficha 5: a morada é um objeto Morada, gravado na tabela Moradas.
            // O EF Core grava primeiro a morada e põe o seu Id em MoradaId.
            morada = new Morada
            {
                Rua = "Rua Pedro Nunes",
                Localidade = "Quinta da Nora",
                Cidade = "Coimbra",
                CodigoPostal = "3030-199",
                Pais = "Portugal"
            },
            // Extra da ficha 5: o administrador já está aprovado. Sem esta linha ficava
            // com o valor por omissão, Pendente, como qualquer utilizador acabado de registar.
            Estado = EstadoUtilizador.Activo,
            // Conta já confirmada: o administrador entra logo, mesmo que o Program.cs
            // volte a exigir confirmação (RequireConfirmedAccount = true).
            EmailConfirmed = true,
            PhoneNumberConfirmed = true
        };
        // Confirma que nenhum utilizador já gravado tem o Id deste objeto novo.
        if (userManager.Users.All(u => u.Id != defaultUser.Id))
        {
            // Só cria o administrador se ainda não houver ninguém com este email.
            var user = await userManager.FindByEmailAsync(defaultUser.Email);
            if (user == null)
            {
                // Grava o utilizador. A palavra-passe não é guardada: guarda-se o seu hash.
                // A palavra-passe inicial é lida de uma variável de ambiente para não ficar exposta no repositório.
                var passwordAdmin = Environment.GetEnvironmentVariable("MYHOTELS_ADMIN_PASSWORD");
                if (string.IsNullOrWhiteSpace(passwordAdmin))
                    throw new InvalidOperationException("Defina MYHOTELS_ADMIN_PASSWORD antes de criar o administrador inicial.");
                await userManager.CreateAsync(defaultUser, passwordAdmin);
                // Dá-lhe o role Admin: uma linha na tabela AspNetUserRoles.
                await userManager.AddToRoleAsync(defaultUser, "Admin");
            }
        }
    }

    // Dados iniciais de demonstração para a plataforma MyHotels.
    // Só são inseridos quando ainda não existem hotéis.
    public static async Task CriaDadosExemplo(ApplicationDbContext context)
    {
        if (await context.Hoteis.AnyAsync())
            return;

        var categoriaHotel = new CategoriaAlojamento { Nome = "Quartos", Descricao = "Quartos confortáveis para estadias curtas.", Ordem = 1 };
        var categoriaSuite = new CategoriaAlojamento { Nome = "Suites", Descricao = "Alojamentos espaçosos com comodidades adicionais.", Ordem = 2 };
        var categoriaApartamento = new CategoriaAlojamento { Nome = "Apartamentos", Descricao = "Apartamentos equipados para estadias independentes.", Ordem = 3 };

        var hotelCoimbra = new Hotel
        {
            Nome = "Hotel Mondego",
            Localidade = "Coimbra",
            Morada = "Largo das Ameias, Coimbra",
            Descricao = "Uma estadia acolhedora no centro histórico de Coimbra.",
            Ativo = true
        };
        var hotelPorto = new Hotel
        {
            Nome = "Porto Riverside Hotel",
            Localidade = "Porto",
            Morada = "Cais da Ribeira, Porto",
            Descricao = "Desfrute da cidade junto ao rio Douro.",
            Ativo = true
        };
        var hotelLisboa = new Hotel
        {
            Nome = "Lisboa Garden Stay",
            Localidade = "Lisboa",
            Morada = "Avenida da Liberdade, Lisboa",
            Descricao = "Conforto e tranquilidade no coração de Lisboa.",
            Ativo = true
        };

        context.CategoriasAlojamento.AddRange(categoriaHotel, categoriaSuite, categoriaApartamento);
        context.Hoteis.AddRange(hotelCoimbra, hotelPorto, hotelLisboa);

        context.Alojamentos.AddRange(
            new Alojamento
            {
                Nome = "Quarto Duplo Mondego",
                Descricao = "Quarto duplo luminoso, com casa de banho privativa e pequeno-almoço opcional.",
                PrecoPorNoite = 89m, Capacidade = 2, QuantidadeDisponivel = 8,
                DisponivelParaReserva = true, EmDestaque = true,
                Hotel = hotelCoimbra, Categoria = categoriaHotel
            },
            new Alojamento
            {
                Nome = "Suite Universitária",
                Descricao = "Suite ampla, ideal para uma escapadinha a dois.",
                PrecoPorNoite = 124m, Capacidade = 2, QuantidadeDisponivel = 3,
                DisponivelParaReserva = true, EmDestaque = true,
                Hotel = hotelCoimbra, Categoria = categoriaSuite
            },
            new Alojamento
            {
                Nome = "Quarto Ribeira",
                Descricao = "Quarto confortável com vista para a zona histórica da Ribeira.",
                PrecoPorNoite = 109m, Capacidade = 2, QuantidadeDisponivel = 5,
                DisponivelParaReserva = true, EmDestaque = true,
                Hotel = hotelPorto, Categoria = categoriaHotel
            },
            new Alojamento
            {
                Nome = "Suite Douro",
                Descricao = "Suite com área de estar e vista sobre o rio.",
                PrecoPorNoite = 159m, Capacidade = 3, QuantidadeDisponivel = 2,
                DisponivelParaReserva = true, EmDestaque = false,
                Hotel = hotelPorto, Categoria = categoriaSuite
            },
            new Alojamento
            {
                Nome = "Apartamento Baixa",
                Descricao = "Apartamento equipado, próximo dos principais pontos de interesse.",
                PrecoPorNoite = 139m, Capacidade = 4, QuantidadeDisponivel = 4,
                DisponivelParaReserva = true, EmDestaque = true,
                Hotel = hotelLisboa, Categoria = categoriaApartamento
            },
            new Alojamento
            {
                Nome = "Quarto Jardim",
                Descricao = "Quarto tranquilo com acesso a um jardim interior.",
                PrecoPorNoite = 95m, Capacidade = 2, QuantidadeDisponivel = 6,
                DisponivelParaReserva = true, EmDestaque = false,
                Hotel = hotelLisboa, Categoria = categoriaHotel
            }
        );

        await context.SaveChangesAsync();
    }
}