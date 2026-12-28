using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;
using RESTfulAPI.Mappers;

namespace RESTfulAPI.Controllers;

[ApiController]
[Route("api/myhotels/reservas")]
[Authorize(Roles = Perfis.Cliente)]
public class ReservasMyHotelsController(AppDbContext db) : ControllerBase
{
    /// <summary>Devolve o histórico de reservas do cliente autenticado, incluindo as respetivas linhas.</summary>
    [HttpGet("minhas")]
    public async Task<IActionResult> ObterMinhasReservas(CancellationToken cancellationToken)
    {
        var clienteId = ObterClienteId();
        if (clienteId is null) return Unauthorized();

        var reservas = await db.Reservas
            .AsNoTracking()
            .Where(r => r.ClienteId == clienteId)
            .Include(r => r.Linhas)
            .OrderByDescending(r => r.DataCriacao)
            .ToListAsync(cancellationToken);

        return Ok(reservas.Select(r => r.ToDto()));
    }

    /// <summary>Cria uma reserva para um ou vários tipos de alojamento do mesmo hotel.</summary>
    [HttpPost]
    public async Task<IActionResult> CriarReserva(
        [FromBody] CriarReservaMyHotelsDto dto,
        CancellationToken cancellationToken)
    {
        var clienteId = ObterClienteId();
        if (clienteId is null) return Unauthorized();

        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        if (dto.DataEntrada < hoje || dto.DataSaida <= dto.DataEntrada)
            return Problem(detail: "Selecione datas de entrada e saída válidas.", statusCode: StatusCodes.Status400BadRequest);

        var noites = dto.DataSaida.DayNumber - dto.DataEntrada.DayNumber;
        if (noites > 60)
            return Problem(detail: "A duração máxima de uma reserva é de 60 noites.", statusCode: StatusCodes.Status400BadRequest);

        // Não permite repetir o mesmo alojamento em várias linhas do pedido.
        var idsAlojamentos = dto.Linhas.Select(l => l.AlojamentoId).ToList();
        if (idsAlojamentos.Distinct().Count() != idsAlojamentos.Count)
            return Problem(detail: "Cada tipo de alojamento só pode aparecer uma vez na reserva.", statusCode: StatusCodes.Status400BadRequest);

        await using var transacao = await db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);

        var cliente = await db.Users.SingleOrDefaultAsync(u => u.Id == clienteId, cancellationToken);
        if (cliente is null || cliente.Estado != EstadoUtilizador.Activo)
            return Unauthorized();

        var alojamentos = await db.Alojamentos
            .Include(a => a.Hotel)
            .Include(a => a.Categoria)
            .Where(a => idsAlojamentos.Contains(a.Id))
            .ToListAsync(cancellationToken);

        if (alojamentos.Count != idsAlojamentos.Count)
            return Problem(detail: "Um ou mais alojamentos selecionados não existem.", statusCode: StatusCodes.Status404NotFound);

        if (alojamentos.Any(a => !a.DisponivelParaReserva || !a.Hotel.Ativo || !a.Categoria.Ativa))
            return Problem(detail: "Um ou mais alojamentos selecionados já não estão disponíveis para reserva.", statusCode: StatusCodes.Status409Conflict);

        // Todos os alojamentos de uma reserva têm de pertencer ao mesmo hotel.
        if (alojamentos.Select(a => a.HotelId).Distinct().Count() != 1)
            return Problem(detail: "Todos os alojamentos de uma reserva têm de pertencer ao mesmo hotel.", statusCode: StatusCodes.Status400BadRequest);

        var linhasReserva = new List<LinhaReserva>();
        decimal total = 0;

        foreach (var linhaPedido in dto.Linhas)
        {
            var alojamento = alojamentos.Single(a => a.Id == linhaPedido.AlojamentoId);

            if (linhaPedido.Quantidade > alojamento.QuantidadeDisponivel)
                return Problem(detail: $"A quantidade selecionada para '{alojamento.Nome}' não está disponível.", statusCode: StatusCodes.Status409Conflict);

            var ocupacaoMaxima = await ObterOcupacaoMaximaAsync(
                alojamento.Id, dto.DataEntrada, dto.DataSaida, cancellationToken);

            if (ocupacaoMaxima + linhaPedido.Quantidade > alojamento.QuantidadeDisponivel)
                return Problem(detail: $"Não existe disponibilidade suficiente para '{alojamento.Nome}' nas datas selecionadas.", statusCode: StatusCodes.Status409Conflict);

            total += alojamento.PrecoPorNoite * noites * linhaPedido.Quantidade;

            linhasReserva.Add(new LinhaReserva
            {
                AlojamentoId = alojamento.Id,
                Quantidade = linhaPedido.Quantidade,
                PrecoPorNoite = alojamento.PrecoPorNoite,
                NomeAlojamento = alojamento.Nome,
                NomeHotel = alojamento.Hotel.Nome,
                NomeCategoria = alojamento.Categoria.Nome
            });
        }

        var nomeCliente = string.Join(" ", new[] { cliente.Nome, cliente.Apelido }
            .Where(p => !string.IsNullOrWhiteSpace(p)));

        var reserva = new Reserva
        {
            Numero = "MH-" + Guid.NewGuid().ToString("N")[..10].ToUpperInvariant(),
            ClienteId = clienteId,
            DataCriacao = DateTime.UtcNow,
            DataEntrada = dto.DataEntrada,
            DataSaida = dto.DataSaida,
            Estado = EstadoReserva.AguardaPagamento,
            Total = total,
            NomeCliente = string.IsNullOrWhiteSpace(nomeCliente) ? cliente.Email ?? "Cliente" : nomeCliente,
            EmailCliente = cliente.Email ?? "",
            Linhas = linhasReserva
        };

        db.Reservas.Add(reserva);
        await db.SaveChangesAsync(cancellationToken);
        await transacao.CommitAsync(cancellationToken);

        return Ok(reserva.ToDto());
    }

    /// <summary>Regista o pagamento de demonstração de uma reserva pertencente ao cliente autenticado.</summary>
    [HttpPost("{id:int}/pagamento-simulado")]
    public async Task<IActionResult> ConfirmarPagamentoSimulado(int id, CancellationToken cancellationToken)
    {
        var clienteId = ObterClienteId();
        if (clienteId is null) return Unauthorized();

        var reserva = await db.Reservas.SingleOrDefaultAsync(
            r => r.Id == id && r.ClienteId == clienteId, cancellationToken);

        if (reserva is null) return Problem(detail: "Reserva não encontrada.", statusCode: StatusCodes.Status404NotFound);
        if (reserva.Estado != EstadoReserva.AguardaPagamento)
            return Problem(detail: "Esta reserva não está pendente de pagamento.", statusCode: StatusCodes.Status409Conflict);

        // O pagamento deixa a reserva no estado Paga. A confirmação é uma operação
        // distinta, realizada na aplicação de gestão pelo funcionário/administrador.
        reserva.Estado = EstadoReserva.Paga;
        reserva.DataPagamento = DateTime.UtcNow;
        reserva.ReferenciaPagamento = "SIM-" + Guid.NewGuid().ToString("N")[..12].ToUpperInvariant();

        await db.SaveChangesAsync(cancellationToken);

        return Ok(new
        {
            reserva.Id,
            reserva.Numero,
            reserva.Estado,
            reserva.DataPagamento,
            reserva.ReferenciaPagamento,
            Mensagem = "Pagamento de demonstração confirmado com sucesso."
        });
    }

    // Devolve o maior número de unidades já reservadas em simultâneo durante o intervalo.
    // Calcula a ocupação simultânea por eventos de entrada e saída, respeitando o intervalo [entrada, saída[.
    private async Task<int> ObterOcupacaoMaximaAsync(
        int alojamentoId,
        DateOnly dataEntrada,
        DateOnly dataSaida,
        CancellationToken cancellationToken)
    {
        var reservasSobrepostas = await db.LinhasReserva
            .Where(l => l.AlojamentoId == alojamentoId
                && l.Reserva.DataEntrada < dataSaida
                && l.Reserva.DataSaida > dataEntrada
                && l.Reserva.Estado != EstadoReserva.Cancelada
                && l.Reserva.Estado != EstadoReserva.Rejeitada)
            .Select(l => new
            {
                l.Quantidade,
                l.Reserva.DataEntrada,
                l.Reserva.DataSaida
            })
            .ToListAsync(cancellationToken);

        // A data de saída não conta como noite ocupada.
        var eventos = new SortedDictionary<int, int>();
        foreach (var reservaExistente in reservasSobrepostas)
        {
            var inicio = Math.Max(reservaExistente.DataEntrada.DayNumber, dataEntrada.DayNumber);
            var fim = Math.Min(reservaExistente.DataSaida.DayNumber, dataSaida.DayNumber);

            if (inicio >= fim)
                continue;

            eventos[inicio] = eventos.GetValueOrDefault(inicio) + reservaExistente.Quantidade;
            eventos[fim] = eventos.GetValueOrDefault(fim) - reservaExistente.Quantidade;
        }

        var ocupacaoAtual = 0;
        var ocupacaoMaxima = 0;
        foreach (var evento in eventos)
        {
            ocupacaoAtual += evento.Value;
            ocupacaoMaxima = Math.Max(ocupacaoMaxima, ocupacaoAtual);
        }

        return ocupacaoMaxima;
    }

    private string? ObterClienteId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
}
