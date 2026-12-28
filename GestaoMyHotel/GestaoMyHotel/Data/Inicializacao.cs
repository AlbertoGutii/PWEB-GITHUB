using GestaoMyHotel.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Hosting;

namespace GestaoMyHotel.Data;

// Inicializa os perfis, as contas de demonstração e os dados de catálogo.
// A execução é idempotente: os registos existentes são preservados e só se acrescenta o que falta.
public static class Inicializacao
{
    private const string PalavraPasseDemonstracao = "Is3C..00";

    public static async Task CriaDadosIniciais(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager)
    {
        string[] roles = ["Admin", "Gestor", "Cliente"];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var resultado = await roleManager.CreateAsync(new IdentityRole(role));
                if (!resultado.Succeeded)
                    throw new InvalidOperationException(
                        $"Não foi possível criar o perfil {role}: " +
                        string.Join("; ", resultado.Errors.Select(e => e.Description)));
            }
        }

        // Conta de administração utilizada na demonstração e na primeira configuração.
        await CriaContaDemonstracaoAsync(
            userManager,
            "8b053feb-74fb-4678-aaab-49f78b40709e",
            "admin@localhost.com", "Administrador", "Local",
            EstadoUtilizador.Activo, "Admin",
            new Morada
            {
                Rua = "Rua Pedro Nunes",
                Localidade = "Quinta da Nora",
                Cidade = "Coimbra",
                CodigoPostal = "3030-199",
                Pais = "Portugal"
            },
            "910000001", 200000004,
            new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Utc));

        // Contas presentes no conjunto de demonstração do ficheiro SQL.
        await CriaContaDemonstracaoAsync(
            userManager, "ef947aeb-5a8e-4648-87d3-870c38594919",
            "gestor@myhotels.pt", "Gonçalo", "Gestor",
            EstadoUtilizador.Activo, "Gestor",
            new Morada { Rua = "Rua da Sofia 10", Localidade = "Baixa", Cidade = "Coimbra", CodigoPostal = "3000-389", Pais = "Portugal" },
            "910000002", 200011111,
            new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc));

        await CriaContaDemonstracaoAsync(
            userManager, "77513c9e-6e32-4c1e-95e7-67aa5b3bfe06",
            "ana.silva@myhotels.pt", "Ana", "Silva",
            EstadoUtilizador.Activo, "Cliente",
            new Morada { Rua = "Rua de Santa Catarina 50", Localidade = "Bonfim", Cidade = "Porto", CodigoPostal = "4000-442", Pais = "Portugal" },
            "910000003", 200022229,
            new DateTime(2026, 12, 3, 10, 0, 0, DateTimeKind.Utc));

        await CriaContaDemonstracaoAsync(
            userManager, "697fc63f-f8da-4a4e-9a1f-44025647c997",
            "bruno.costa@myhotels.pt", "Bruno", "Costa",
            EstadoUtilizador.Activo, "Cliente",
            new Morada { Rua = "Rua Augusta 20", Localidade = "Baixa", Cidade = "Lisboa", CodigoPostal = "1100-053", Pais = "Portugal" },
            "910000004", 200033336,
            new DateTime(2026, 12, 4, 10, 0, 0, DateTimeKind.Utc));

        await CriaContaDemonstracaoAsync(
            userManager, "3b3ce955-f3e2-4f4a-af3d-453b8ac431d3",
            "pendente@myhotels.pt", "Carla", "Santos",
            EstadoUtilizador.Pendente, "Cliente",
            new Morada { Rua = "Avenida Central 5", Localidade = "São José", Cidade = "Braga", CodigoPostal = "4710-229", Pais = "Portugal" },
            "910000005", 200044443,
            new DateTime(2026, 12, 5, 10, 0, 0, DateTimeKind.Utc));

        // Contas adicionais para demonstrar a aprovação de novos registos de cliente e funcionário.
        await CriaContaDemonstracaoAsync(
            userManager, "b84b4c52-93b1-4bd0-8d16-0b7f86e0f101",
            "cliente@localhost.com", "Cliente", "Demonstração",
            EstadoUtilizador.Pendente, "Cliente", null, null, null, null);

        await CriaContaDemonstracaoAsync(
            userManager, "b84b4c52-93b1-4bd0-8d16-0b7f86e0f102",
            "funcionario@localhost.com", "Funcionário", "Demonstração",
            EstadoUtilizador.Pendente, "Gestor", null, null, null, null);
    }

    // Cria uma conta com identificador estável para que as reservas de demonstração
    // possam relacionar-se sempre com o mesmo cliente. Nunca altera uma conta existente.
    private static async Task CriaContaDemonstracaoAsync(
        UserManager<ApplicationUser> userManager,
        string id,
        string email,
        string nome,
        string apelido,
        string estado,
        string perfil,
        Morada? morada,
        string? telemovel,
        long? nif,
        DateTime? dataRegisto)
    {
        var utilizador = await userManager.FindByIdAsync(id) ?? await userManager.FindByEmailAsync(email);

        if (utilizador is null)
        {
            utilizador = new ApplicationUser
            {
                Id = id,
                UserName = email,
                Email = email,
                Nome = nome,
                Apelido = apelido,
                Estado = estado,
                morada = morada,
                Telemovel = telemovel,
                NIF = nif,
                DataRegisto = dataRegisto ?? DateTime.UtcNow,
                EmailConfirmed = true,
                PhoneNumberConfirmed = true
            };

            var criacao = await userManager.CreateAsync(utilizador, PalavraPasseDemonstracao);
            if (!criacao.Succeeded)
                throw new InvalidOperationException(
                    $"Não foi possível criar a conta de demonstração {email}: " +
                    string.Join("; ", criacao.Errors.Select(e => e.Description)));
        }

        // Mantém sincronizados o email e o nome de utilizador das contas existentes.
        // Isto também migra as contas antigas do conjunto de demonstração.
        if (!string.Equals(utilizador.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            var alteracaoEmail = await userManager.SetEmailAsync(utilizador, email);
            if (!alteracaoEmail.Succeeded)
                throw new InvalidOperationException(
                    $"Não foi possível atualizar o email da conta {id}: " +
                    string.Join("; ", alteracaoEmail.Errors.Select(e => e.Description)));
        }

        if (!string.Equals(utilizador.UserName, email, StringComparison.OrdinalIgnoreCase))
        {
            var alteracaoNomeUtilizador = await userManager.SetUserNameAsync(utilizador, email);
            if (!alteracaoNomeUtilizador.Succeeded)
                throw new InvalidOperationException(
                    $"Não foi possível atualizar o nome de utilizador da conta {id}: " +
                    string.Join("; ", alteracaoNomeUtilizador.Errors.Select(e => e.Description)));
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

    // Insere os dados do catálogo que ainda não existem, sem substituir alterações
    // feitas posteriormente através da área de gestão.
    public static async Task CriaDadosExemplo(
        ApplicationDbContext context,
        IWebHostEnvironment environment)
    {
        var pastaImagens = Path.Combine(environment.ContentRootPath, "wwwroot", "img", "seed");

        var categorias = new Dictionary<string, CategoriaAlojamento>();
        var dadosCategorias = new[]
        {
            new CategoriaAlojamento { Nome = "Quartos", Descricao = "Quartos confortáveis para estadias curtas.", Ordem = 1, Ativa = true },
            new CategoriaAlojamento { Nome = "Suites", Descricao = "Alojamentos espaçosos com comodidades adicionais.", Ordem = 2, Ativa = true },
            new CategoriaAlojamento { Nome = "Apartamentos", Descricao = "Apartamentos equipados para estadias independentes.", Ordem = 3, Ativa = true },
            new CategoriaAlojamento { Nome = "Estúdios", Descricao = "Categoria inativa, usada para demonstrar a gestão.", Ordem = 4, Ativa = false }
        };

        foreach (var dados in dadosCategorias)
        {
            var categoria = await context.CategoriasAlojamento
                .FirstOrDefaultAsync(c => c.Nome == dados.Nome);
            if (categoria is null)
            {
                context.CategoriasAlojamento.Add(dados);
                categoria = dados;
            }
            categorias[dados.Nome] = categoria;
        }
        await context.SaveChangesAsync();

        var hoteis = new Dictionary<string, Hotel>();
        var dadosHoteis = new[]
        {
            new Hotel { Nome = "Hotel Mondego", Localidade = "Coimbra", Morada = "Largo das Ameias, Coimbra", Descricao = "Uma estadia acolhedora no centro histórico de Coimbra.", UrlImagem = "mondego.jpg", Ativo = true },
            new Hotel { Nome = "Porto Riverside Hotel", Localidade = "Porto", Morada = "Cais da Ribeira, Porto", Descricao = "Desfrute da cidade junto ao rio Douro.", UrlImagem = "porto-riverside-hotel.jpg", Ativo = true },
            new Hotel { Nome = "Lisboa Garden Stay", Localidade = "Lisboa", Morada = "Avenida da Liberdade, Lisboa", Descricao = "Conforto e tranquilidade no coração de Lisboa.", UrlImagem = "lisboa-garden-stay.jpg", Ativo = true },
            new Hotel { Nome = "Aparthotel Braga Centro", Localidade = "Braga", Morada = "Avenida Central, Braga", Descricao = "Unidade temporariamente encerrada para obras.", UrlImagem = "apart-baixa.jpg", Ativo = false }
        };

        foreach (var dados in dadosHoteis)
        {
            var hotel = await context.Hoteis.FirstOrDefaultAsync(h => h.Nome == dados.Nome);
            if (hotel is null)
            {
                hotel = dados;
                hotel.Imagem = await LerImagemAsync(pastaImagens, dados.UrlImagem!);
                context.Hoteis.Add(hotel);
            }
            else if (hotel.Imagem is null)
            {
                hotel.Imagem = await LerImagemAsync(pastaImagens, dados.UrlImagem!);
                hotel.UrlImagem ??= dados.UrlImagem;
            }
            hoteis[dados.Nome] = hotel;
        }
        await context.SaveChangesAsync();

        var dadosAlojamentos = new[]
        {
            new { Nome = "Quarto Duplo Mondego", Descricao = "Quarto duplo luminoso, com casa de banho privativa e pequeno-almoço opcional.", Preco = 89m, Capacidade = 2, Quantidade = 8, Disponivel = true, Destaque = true, Imagem = "quarto-duplo-mon.jpg", Hotel = "Hotel Mondego", Categoria = "Quartos" },
            new { Nome = "Suite Universitária", Descricao = "Suite ampla, ideal para uma escapadinha a dois.", Preco = 124m, Capacidade = 2, Quantidade = 3, Disponivel = true, Destaque = true, Imagem = "suite-universitaria.jpg", Hotel = "Hotel Mondego", Categoria = "Suites" },
            new { Nome = "Quarto Ribeira", Descricao = "Quarto confortável com vista para a zona histórica da Ribeira.", Preco = 109m, Capacidade = 2, Quantidade = 5, Disponivel = true, Destaque = true, Imagem = "quarto-ribeira.jpg", Hotel = "Porto Riverside Hotel", Categoria = "Quartos" },
            new { Nome = "Suite Douro", Descricao = "Suite com área de estar e vista sobre o rio.", Preco = 159m, Capacidade = 3, Quantidade = 2, Disponivel = true, Destaque = false, Imagem = "suite-douro.jpg", Hotel = "Porto Riverside Hotel", Categoria = "Suites" },
            new { Nome = "Apartamento Baixa", Descricao = "Apartamento equipado, próximo dos principais pontos de interesse.", Preco = 139m, Capacidade = 4, Quantidade = 4, Disponivel = true, Destaque = true, Imagem = "apart-baixa.jpg", Hotel = "Lisboa Garden Stay", Categoria = "Apartamentos" },
            new { Nome = "Quarto Jardim", Descricao = "Quarto tranquilo com acesso a um jardim interior.", Preco = 95m, Capacidade = 2, Quantidade = 6, Disponivel = true, Destaque = false, Imagem = "quarto-jardim.jpg", Hotel = "Lisboa Garden Stay", Categoria = "Quartos" },
            new { Nome = "Apartamento Mondego Familiar", Descricao = "Apartamento em remodelação, ainda não disponível para reserva.", Preco = 149m, Capacidade = 5, Quantidade = 2, Disponivel = false, Destaque = false, Imagem = "apart-baixa.jpg", Hotel = "Hotel Mondego", Categoria = "Apartamentos" },
            new { Nome = "Apartamento Braga", Descricao = "Apartamento do aparthotel encerrado.", Preco = 99m, Capacidade = 3, Quantidade = 3, Disponivel = false, Destaque = false, Imagem = "quarto-jardim.jpg", Hotel = "Aparthotel Braga Centro", Categoria = "Apartamentos" }
        };

        foreach (var dados in dadosAlojamentos)
        {
            var alojamento = await context.Alojamentos.FirstOrDefaultAsync(a => a.Nome == dados.Nome);
            if (alojamento is null)
            {
                alojamento = new Alojamento
                {
                    Nome = dados.Nome,
                    Descricao = dados.Descricao,
                    PrecoPorNoite = dados.Preco,
                    Capacidade = dados.Capacidade,
                    QuantidadeDisponivel = dados.Quantidade,
                    DisponivelParaReserva = dados.Disponivel,
                    EmDestaque = dados.Destaque,
                    UrlImagem = dados.Imagem,
                    Imagem = await LerImagemAsync(pastaImagens, dados.Imagem),
                    Hotel = hoteis[dados.Hotel],
                    Categoria = categorias[dados.Categoria]
                };
                context.Alojamentos.Add(alojamento);
            }
            else if (alojamento.Imagem is null)
            {
                alojamento.Imagem = await LerImagemAsync(pastaImagens, dados.Imagem);
                alojamento.UrlImagem ??= dados.Imagem;
            }
        }
        await context.SaveChangesAsync();

        await CriaReservasDemonstracaoAsync(context);
    }

    // Completa as reservas de exemplo após garantir os clientes e os alojamentos.
    // Os números fixos tornam a operação segura quando a aplicação arranca repetidamente.
    private static async Task CriaReservasDemonstracaoAsync(ApplicationDbContext context)
    {
        var ana = await context.Users.FirstAsync(u => u.Email == "ana.silva@myhotels.pt");
        var bruno = await context.Users.FirstAsync(u => u.Email == "bruno.costa@myhotels.pt");
        var alojamentos = await context.Alojamentos
            .Include(a => a.Hotel)
            .Include(a => a.Categoria)
            .ToDictionaryAsync(a => a.Nome);

        await AdicionaReservaSeNaoExistirAsync(context, alojamentos, ana,
            "MH-DEMO000001", new DateTime(2026, 12, 20, 12, 0, 0, DateTimeKind.Utc),
            new DateOnly(2027, 2, 5), new DateOnly(2027, 2, 8),
            EstadoReserva.AguardaPagamento, null, null, null,
            [("Quarto Duplo Mondego", 1)]);

        await AdicionaReservaSeNaoExistirAsync(context, alojamentos, ana,
            "MH-DEMO000002", new DateTime(2026, 12, 18, 12, 0, 0, DateTimeKind.Utc),
            new DateOnly(2027, 1, 15), new DateOnly(2027, 1, 18),
            EstadoReserva.Paga, new DateTime(2026, 12, 18, 12, 5, 0, DateTimeKind.Utc),
            "SIM-DEMO00000002", null,
            [("Quarto Ribeira", 1), ("Suite Douro", 1)]);

        await AdicionaReservaSeNaoExistirAsync(context, alojamentos, bruno,
            "MH-DEMO000003", new DateTime(2026, 12, 22, 12, 0, 0, DateTimeKind.Utc),
            new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 4),
            EstadoReserva.Paga, new DateTime(2026, 12, 22, 12, 5, 0, DateTimeKind.Utc),
            "SIM-DEMO00000003", null,
            [("Apartamento Baixa", 2)]);

        await AdicionaReservaSeNaoExistirAsync(context, alojamentos, bruno,
            "MH-DEMO000004", new DateTime(2026, 12, 15, 12, 0, 0, DateTimeKind.Utc),
            new DateOnly(2027, 1, 10), new DateOnly(2027, 1, 12),
            EstadoReserva.Confirmada, new DateTime(2026, 12, 15, 12, 5, 0, DateTimeKind.Utc),
            "SIM-DEMO00000004", null,
            [("Suite Universitária", 1)]);

        await AdicionaReservaSeNaoExistirAsync(context, alojamentos, ana,
            "MH-DEMO000005", new DateTime(2026, 11, 20, 12, 0, 0, DateTimeKind.Utc),
            new DateOnly(2026, 12, 10), new DateOnly(2026, 12, 13),
            EstadoReserva.Confirmada, new DateTime(2026, 11, 20, 12, 5, 0, DateTimeKind.Utc),
            "SIM-DEMO00000005", new DateTime(2026, 11, 20, 15, 0, 0, DateTimeKind.Utc),
            [("Quarto Jardim", 1)]);

        await AdicionaReservaSeNaoExistirAsync(context, alojamentos, bruno,
            "MH-DEMO000006", new DateTime(2026, 12, 5, 12, 0, 0, DateTimeKind.Utc),
            new DateOnly(2027, 1, 20), new DateOnly(2027, 1, 22),
            EstadoReserva.Rejeitada, null, null, null,
            [("Suite Douro", 2)]);

        await AdicionaReservaSeNaoExistirAsync(context, alojamentos, ana,
            "MH-DEMO000007", new DateTime(2026, 12, 2, 12, 0, 0, DateTimeKind.Utc),
            new DateOnly(2027, 2, 20), new DateOnly(2027, 2, 23),
            EstadoReserva.Cancelada, null, null, null,
            [("Apartamento Baixa", 1)]);
    }

    // Calcula o total a partir dos preços e noites e guarda os dados históricos de cada linha.
    private static async Task AdicionaReservaSeNaoExistirAsync(
        ApplicationDbContext context,
        IReadOnlyDictionary<string, Alojamento> alojamentos,
        ApplicationUser cliente,
        string numero,
        DateTime dataCriacao,
        DateOnly entrada,
        DateOnly saida,
        string estado,
        DateTime? dataPagamento,
        string? referenciaPagamento,
        DateTime? dataExpedicaoDocumentos,
        (string Nome, int Quantidade)[] itens)
    {
        if (await context.Reservas.AnyAsync(r => r.Numero == numero))
            return;

        var noites = saida.DayNumber - entrada.DayNumber;
        var linhas = itens.Select(item =>
        {
            var alojamento = alojamentos[item.Nome];
            return new LinhaReserva
            {
                Alojamento = alojamento,
                Quantidade = item.Quantidade,
                PrecoPorNoite = alojamento.PrecoPorNoite,
                NomeAlojamento = alojamento.Nome,
                NomeHotel = alojamento.Hotel.Nome,
                NomeCategoria = alojamento.Categoria.Nome
            };
        }).ToList();

        var total = linhas.Sum(l => l.PrecoPorNoite * noites * l.Quantidade);
        context.Reservas.Add(new Reserva
        {
            Numero = numero,
            ClienteId = cliente.Id,
            DataCriacao = dataCriacao,
            DataEntrada = entrada,
            DataSaida = saida,
            Estado = estado,
            Total = total,
            DataPagamento = dataPagamento,
            ReferenciaPagamento = referenciaPagamento,
            DataExpedicaoDocumentos = dataExpedicaoDocumentos,
            NomeCliente = $"{cliente.Nome} {cliente.Apelido}".Trim(),
            EmailCliente = cliente.Email ?? "",
            Linhas = linhas
        });
        await context.SaveChangesAsync();
    }

    // Lê a fotografia original para guardar os bytes na coluna Imagem da base de dados.
    private static async Task<byte[]> LerImagemAsync(string pasta, string ficheiro)
    {
        var caminho = Path.Combine(pasta, ficheiro);
        if (!File.Exists(caminho))
            throw new FileNotFoundException(
                $"A imagem de demonstração '{ficheiro}' não foi encontrada em '{pasta}'.", caminho);

        return await File.ReadAllBytesAsync(caminho);
    }
}
