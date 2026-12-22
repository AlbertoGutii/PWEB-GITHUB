using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Controllers;

[ApiController]
[Route("api/myhotels/reservas")]
[Authorize]
public class ReservasMyHotelsController(AppDbContext db) : ControllerBase
{
    [HttpGet("minhas")]
    public async Task<IActionResult> ObterMinhasReservas(CancellationToken cancellationToken)
    {
        var clienteId = ObterClienteId();
        if (clienteId is null) return Unauthorized();

        var reservas = await db.Reservas
            .AsNoTracking()
            .Where(r => r.ClienteId == clienteId)
            .OrderByDescending(r => r.DataCriacao)
            .Select(r => new
            {
                r.Id, r.Numero, r.DataCriacao, r.DataEntrada, r.DataSaida,
                r.Estado, r.Total, r.DataPagamento,
                Linhas = r.Linhas.Select(l => new
                {
                    l.Id, l.NomeAlojamento, l.NomeHotel, l.NomeCategoria,
                    l.Quantidade, l.PrecoPorNoite
                })
            })
            .ToListAsync(cancellationToken);

        return Ok(reservas);
    }

    [HttpPost]
    public async Task<IActionResult> CriarReserva(CriarReservaMyHotelsDto dto, CancellationToken cancellationToken)
    {
        var clienteId = ObterClienteId();
        if (clienteId is null) return Unauthorized();

        var hoje = DateOnly.FromDateTime(DateTime.UtcNow);
        if (dto.DataEntrada < hoje || dto.DataSaida <= dto.DataEntrada)
            return BadRequest(new { mensagem = "Selecione datas de entrada e saída válidas." });

        var noites = dto.DataSaida.DayNumber - dto.DataEntrada.DayNumber;
        if (noites > 60)
            return BadRequest(new { mensagem = "A duração máxima de uma reserva é de 60 noites." });

        await using var transacao = await db.Database.BeginTransactionAsync(
            System.Data.IsolationLevel.Serializable, cancellationToken);

        var cliente = await db.Users.SingleOrDefaultAsync(u => u.Id == clienteId, cancellationToken);
        if (cliente is null) return Unauthorized();

        var alojamento = await db.Alojamentos
            .Include(a => a.Hotel)
            .Include(a => a.Categoria)
            .SingleOrDefaultAsync(a => a.Id == dto.AlojamentoId, cancellationToken);

        if (alojamento is null || !alojamento.DisponivelParaReserva || !alojamento.Hotel.Ativo || !alojamento.Categoria.Ativa)
            return NotFound(new { mensagem = "O alojamento selecionado não está disponível." });

        if (dto.Quantidade > alojamento.QuantidadeDisponivel)
            return Conflict(new { mensagem = "A quantidade selecionada não está disponível." });

        var quantidadeReservada = await db.LinhasReserva
            .Where(l => l.AlojamentoId == dto.AlojamentoId
                && l.Reserva.DataEntrada < dto.DataSaida
                && l.Reserva.DataSaida > dto.DataEntrada
                && l.Reserva.Estado != EstadoReserva.Cancelada
                && l.Reserva.Estado != EstadoReserva.Rejeitada)
            .SumAsync(l => (int?)l.Quantidade, cancellationToken) ?? 0;

        if (quantidadeReservada + dto.Quantidade > alojamento.QuantidadeDisponivel)
            return Conflict(new { mensagem = "Não existe disponibilidade suficiente para as datas selecionadas." });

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
            Total = alojamento.PrecoPorNoite * noites * dto.Quantidade,
            NomeCliente = string.IsNullOrWhiteSpace(nomeCliente) ? cliente.Email ?? "Cliente" : nomeCliente,
            EmailCliente = cliente.Email ?? "",
            Linhas =
            [
                new LinhaReserva
                {
                    AlojamentoId = alojamento.Id,
                    Quantidade = dto.Quantidade,
                    PrecoPorNoite = alojamento.PrecoPorNoite,
                    NomeAlojamento = alojamento.Nome,
                    NomeHotel = alojamento.Hotel.Nome,
                    NomeCategoria = alojamento.Categoria.Nome
                }
            ]
        };

        db.Reservas.Add(reserva);
        await db.SaveChangesAsync(cancellationToken);
        await transacao.CommitAsync(cancellationToken);

        return CreatedAtAction(nameof(ObterMinhasReservas), new { id = reserva.Id }, new
        {
            reserva.Id, reserva.Numero, reserva.DataEntrada, reserva.DataSaida,
            reserva.Estado, reserva.Total
        });
    }

    [HttpPost("{id:int}/pagamento-simulado")]
    public async Task<IActionResult> ConfirmarPagamentoSimulado(int id, CancellationToken cancellationToken)
    {
        var clienteId = ObterClienteId();
        if (clienteId is null) return Unauthorized();

        var reserva = await db.Reservas.SingleOrDefaultAsync(
            r => r.Id == id && r.ClienteId == clienteId, cancellationToken);

        if (reserva is null) return NotFound(new { mensagem = "Reserva não encontrada." });
        if (reserva.Estado != EstadoReserva.AguardaPagamento)
            return Conflict(new { mensagem = "Esta reserva não está pendente de pagamento." });

        reserva.Estado = EstadoReserva.Confirmada;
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

    private string? ObterClienteId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
}
