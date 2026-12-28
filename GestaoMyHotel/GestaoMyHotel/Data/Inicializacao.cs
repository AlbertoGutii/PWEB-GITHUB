using GestaoMyHotel.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;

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
        // Os roles por omissão: os três perfis de utilizador da aplicação
        string[] roles = ["Admin", "Gestor", "Cliente"];

        // Perfis definidos para a plataforma: administração, funcionários e clientes.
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
                // Grava o utilizador administrador com a palavra-passe usada no projeto de base.
                // O Identity guarda o hash da palavra-passe, não o texto original.
                await userManager.CreateAsync(defaultUser, "Is3C..00");
                // Dá-lhe o role Admin: uma linha na tabela AspNetUserRoles.
                var atribuicaoAdmin = await userManager.AddToRoleAsync(defaultUser, "Admin");
                if (!atribuicaoAdmin.Succeeded)
                    throw new InvalidOperationException("Não foi possível atribuir o perfil Admin: " +
                        string.Join("; ", atribuicaoAdmin.Errors.Select(e => e.Description)));
            }
        }

        // Contas de demonstração: ambas começam pendentes para permitir testar a aprovação.
        await CriaContaDemonstracaoAsync(
            userManager, "cliente@localhost.com", "Cliente", "Demonstração", "Cliente");
        await CriaContaDemonstracaoAsync(
            userManager, "funcionario@localhost.com", "Funcionário", "Demonstração", "Gestor");
    }

    // Cria uma conta de demonstração apenas se ainda não existir e garante o respetivo perfil.
    // O estado Pendente permite testar o fluxo de aprovação sem bloquear a conta por falta de email.
    private static async Task CriaContaDemonstracaoAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string nome,
        string apelido,
        string perfil)
    {
        var utilizador = await userManager.FindByEmailAsync(email);

        if (utilizador is null)
        {
            utilizador = new ApplicationUser
            {
                UserName = email,
                Email = email,
                Nome = nome,
                Apelido = apelido,
                Estado = EstadoUtilizador.Pendente,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };

            var criacao = await userManager.CreateAsync(utilizador, "Is3C..00");
            if (!criacao.Succeeded)
                throw new InvalidOperationException(
                    $"Não foi possível criar a conta de demonstração {email}: " +
                    string.Join("; ", criacao.Errors.Select(e => e.Description)));
        }

        if (!await userManager.IsInRoleAsync(utilizador, perfil))
        {
            var atribuicao = await userManager.AddToRoleAsync(utilizador, perfil);
            if (!atribuicao.Succeeded)
                throw new InvalidOperationException(
                    $"Não foi possível atribuir o perfil {perfil} a {email}: " +
                    string.Join("; ", atribuicao.Errors.Select(e => e.Description)));
        }
    }

    // Dados iniciais de demonstração para a plataforma MyHotels.
    // Só são inseridos quando ainda não existem hotéis.
    public static async Task CriaDadosExemplo(ApplicationDbContext context, IWebHostEnvironment environment)
    {
        // Se os dados de demonstração já existem, completa apenas as imagens em falta.
        // Nunca substitui uma fotografia que tenha sido carregada posteriormente pela gestão.
        if (await context.Hoteis.AnyAsync())
        {
            await CompletaImagensDadosExemplo(context, environment);
            return;
        }

        var pastaImagens = Path.Combine(environment.ContentRootPath, "wwwroot", "img", "seed");

        var categoriaHotel = new CategoriaAlojamento { Nome = "Quartos", Descricao = "Quartos confortáveis para estadias curtas.", Ordem = 1 };
        var categoriaSuite = new CategoriaAlojamento { Nome = "Suites", Descricao = "Alojamentos espaçosos com comodidades adicionais.", Ordem = 2 };
        var categoriaApartamento = new CategoriaAlojamento { Nome = "Apartamentos", Descricao = "Apartamentos equipados para estadias independentes.", Ordem = 3 };

        var hotelCoimbra = new Hotel
        {
            Nome = "Hotel Mondego",
            Localidade = "Coimbra",
            Morada = "Largo das Ameias, Coimbra",
            Descricao = "Uma estadia acolhedora no centro histórico de Coimbra.",
            UrlImagem = "mondego.jpg",
            Imagem = await LerImagemAsync(pastaImagens, "mondego.jpg"),
            Ativo = true
        };
        var hotelPorto = new Hotel
        {
            Nome = "Porto Riverside Hotel",
            Localidade = "Porto",
            Morada = "Cais da Ribeira, Porto",
            Descricao = "Desfrute da cidade junto ao rio Douro.",
            UrlImagem = "porto-riverside-hotel.jpg",
            Imagem = await LerImagemAsync(pastaImagens, "porto-riverside-hotel.jpg"),
            Ativo = true
        };
        var hotelLisboa = new Hotel
        {
            Nome = "Lisboa Garden Stay",
            Localidade = "Lisboa",
            Morada = "Avenida da Liberdade, Lisboa",
            Descricao = "Conforto e tranquilidade no coração de Lisboa.",
            UrlImagem = "lisboa-garden-stay.jpg",
            Imagem = await LerImagemAsync(pastaImagens, "lisboa-garden-stay.jpg"),
            Ativo = true
        };

        context.CategoriasAlojamento.AddRange(categoriaHotel, categoriaSuite, categoriaApartamento);
        context.Hoteis.AddRange(hotelCoimbra, hotelPorto, hotelLisboa);

        context.Alojamentos.AddRange(
            new Alojamento
            {
                Nome = "Quarto Duplo Mondego",
                UrlImagem = "quarto-duplo-mon.jpg",
                Imagem = await LerImagemAsync(pastaImagens, "quarto-duplo-mon.jpg"),
                Descricao = "Quarto duplo luminoso, com casa de banho privativa e pequeno-almoço opcional.",
                PrecoPorNoite = 89m, Capacidade = 2, QuantidadeDisponivel = 8,
                DisponivelParaReserva = true, EmDestaque = true,
                Hotel = hotelCoimbra, Categoria = categoriaHotel
            },
            new Alojamento
            {
                Nome = "Suite Universitária",
                UrlImagem = "suite-universitaria.jpg",
                Imagem = await LerImagemAsync(pastaImagens, "suite-universitaria.jpg"),
                Descricao = "Suite ampla, ideal para uma escapadinha a dois.",
                PrecoPorNoite = 124m, Capacidade = 2, QuantidadeDisponivel = 3,
                DisponivelParaReserva = true, EmDestaque = true,
                Hotel = hotelCoimbra, Categoria = categoriaSuite
            },
            new Alojamento
            {
                Nome = "Quarto Ribeira",
                UrlImagem = "quarto-ribeira.jpg",
                Imagem = await LerImagemAsync(pastaImagens, "quarto-ribeira.jpg"),
                Descricao = "Quarto confortável com vista para a zona histórica da Ribeira.",
                PrecoPorNoite = 109m, Capacidade = 2, QuantidadeDisponivel = 5,
                DisponivelParaReserva = true, EmDestaque = true,
                Hotel = hotelPorto, Categoria = categoriaHotel
            },
            new Alojamento
            {
                Nome = "Suite Douro",
                UrlImagem = "suite-douro.jpg",
                Imagem = await LerImagemAsync(pastaImagens, "suite-douro.jpg"),
                Descricao = "Suite com área de estar e vista sobre o rio.",
                PrecoPorNoite = 159m, Capacidade = 3, QuantidadeDisponivel = 2,
                DisponivelParaReserva = true, EmDestaque = false,
                Hotel = hotelPorto, Categoria = categoriaSuite
            },
            new Alojamento
            {
                Nome = "Apartamento Baixa",
                UrlImagem = "apart-baixa.jpg",
                Imagem = await LerImagemAsync(pastaImagens, "apart-baixa.jpg"),
                Descricao = "Apartamento equipado, próximo dos principais pontos de interesse.",
                PrecoPorNoite = 139m, Capacidade = 4, QuantidadeDisponivel = 4,
                DisponivelParaReserva = true, EmDestaque = true,
                Hotel = hotelLisboa, Categoria = categoriaApartamento
            },
            new Alojamento
            {
                Nome = "Quarto Jardim",
                UrlImagem = "quarto-jardim.jpg",
                Imagem = await LerImagemAsync(pastaImagens, "quarto-jardim.jpg"),
                Descricao = "Quarto tranquilo com acesso a um jardim interior.",
                PrecoPorNoite = 95m, Capacidade = 2, QuantidadeDisponivel = 6,
                DisponivelParaReserva = true, EmDestaque = false,
                Hotel = hotelLisboa, Categoria = categoriaHotel
            }
        );

        await context.SaveChangesAsync();
    }

    private static async Task CompletaImagensDadosExemplo(
        ApplicationDbContext context, IWebHostEnvironment environment)
    {
        var pastaImagens = Path.Combine(environment.ContentRootPath, "wwwroot", "img", "seed");
        var hoteis = new Dictionary<string, string>
        {
            ["Hotel Mondego"] = "mondego.jpg",
            ["Porto Riverside Hotel"] = "porto-riverside-hotel.jpg",
            ["Lisboa Garden Stay"] = "lisboa-garden-stay.jpg"
        };
        var alojamentos = new Dictionary<string, string>
        {
            ["Quarto Duplo Mondego"] = "quarto-duplo-mon.jpg",
            ["Suite Universitária"] = "suite-universitaria.jpg",
            ["Quarto Ribeira"] = "quarto-ribeira.jpg",
            ["Suite Douro"] = "suite-douro.jpg",
            ["Apartamento Baixa"] = "apart-baixa.jpg",
            ["Quarto Jardim"] = "quarto-jardim.jpg"
        };

        foreach (var hotel in await context.Hoteis.ToListAsync())
        {
            if (hoteis.TryGetValue(hotel.Nome, out var ficheiro) && hotel.Imagem is null)
            {
                hotel.Imagem = await LerImagemAsync(pastaImagens, ficheiro);
                hotel.UrlImagem ??= ficheiro;
            }
        }

        foreach (var alojamento in await context.Alojamentos.ToListAsync())
        {
            if (alojamentos.TryGetValue(alojamento.Nome, out var ficheiro) && alojamento.Imagem is null)
            {
                alojamento.Imagem = await LerImagemAsync(pastaImagens, ficheiro);
                alojamento.UrlImagem ??= ficheiro;
            }
        }

        await context.SaveChangesAsync();
    }

    private static async Task<byte[]> LerImagemAsync(string pasta, string ficheiro)
    {
        var caminho = Path.Combine(pasta, ficheiro);
        if (!File.Exists(caminho))
            throw new FileNotFoundException(
                $"A imagem de demonstração '{ficheiro}' não foi encontrada em '{pasta}'.", caminho);

        return await File.ReadAllBytesAsync(caminho);
    }
}