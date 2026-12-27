using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Data;
using RESTfulAPI.Mappers;

namespace RESTfulAPI.Controllers;

/// <summary>Catálogo público de hotéis e alojamentos MyHotels.</summary>
[ApiController]
[Route("api/myhotels")]
[AllowAnonymous]
public class MyHotelsController(AppDbContext db) : ControllerBase
{
    /// <summary>Lista os hotéis ativos e respetivos dados de apresentação.</summary>
    /// <summary>Devolve hotéis ativos para a página inicial e para a navegação por hotel.</summary>
    [HttpGet("hoteis")]
    public async Task<IActionResult> ObterHoteis(CancellationToken cancellationToken)
    {
        var resultados = await db.Hoteis
            .AsNoTracking()
            .Where(h => h.Ativo)
            .OrderBy(h => h.Nome)
            .Select(h => new
            {
                Hotel = h,
                TotalAlojamentos = h.Alojamentos.Count(a =>
                    a.DisponivelParaReserva && a.Categoria.Ativa)
            })
            .ToListAsync(cancellationToken);

        return Ok(resultados.Select(x => x.Hotel.ToDto(x.TotalAlojamentos)));
    }

    /// <summary>Lista as categorias ativas que têm alojamentos visíveis para os clientes.</summary>
    [HttpGet("categorias")]
    public async Task<IActionResult> ObterCategorias(CancellationToken cancellationToken)
    {
        var resultados = await db.CategoriasAlojamento
            .AsNoTracking()
            .Where(c => c.Ativa && c.Alojamentos.Any(a =>
                a.DisponivelParaReserva && a.Hotel.Ativo))
            .OrderBy(c => c.Ordem)
            .ThenBy(c => c.Nome)
            .Select(c => new
            {
                Categoria = c,
                TotalAlojamentos = c.Alojamentos.Count(a =>
                    a.DisponivelParaReserva && a.Hotel.Ativo)
            })
            .ToListAsync(cancellationToken);

        return Ok(resultados.Select(x => x.Categoria.ToDto(x.TotalAlojamentos)));
    }

    /// <summary>Lista alojamentos disponíveis, com filtros opcionais por hotel e categoria.</summary>
    [HttpGet("alojamentos")]
    public async Task<IActionResult> ObterAlojamentos(
        [FromQuery] int? hotelId,
        [FromQuery] int? categoriaId,
        CancellationToken cancellationToken)
    {
        var consulta = db.Alojamentos
            .AsNoTracking()
            .Where(a => a.DisponivelParaReserva && a.Hotel.Ativo && a.Categoria.Ativa);

        if (hotelId.HasValue)
            consulta = consulta.Where(a => a.HotelId == hotelId.Value);

        if (categoriaId.HasValue)
            consulta = consulta.Where(a => a.CategoriaAlojamentoId == categoriaId.Value);

        var alojamentos = await consulta
            .Include(a => a.Hotel)
            .Include(a => a.Categoria)
            .OrderBy(a => a.Hotel.Nome)
            .ThenBy(a => a.Nome)
            .ToListAsync(cancellationToken);

        return Ok(alojamentos.Select(a => a.ToDto()));
    }

    /// <summary>Devolve um alojamento disponível pelo respetivo identificador.</summary>
    [HttpGet("alojamentos/{id:int}")]
    public async Task<IActionResult> ObterAlojamento(int id, CancellationToken cancellationToken)
    {
        var alojamento = await db.Alojamentos
            .AsNoTracking()
            .Where(a => a.Id == id && a.DisponivelParaReserva && a.Hotel.Ativo && a.Categoria.Ativa)
            .Include(a => a.Hotel)
            .Include(a => a.Categoria)
            .SingleOrDefaultAsync(cancellationToken);

        return alojamento is null ? NotFound() : Ok(alojamento.ToDto());
    }

    /// <summary>Devolve um alojamento aleatório para a área de destaque da página inicial.</summary>
    [HttpGet("destaque")]
    public async Task<IActionResult> ObterDestaque(CancellationToken cancellationToken)
    {
        var ids = await db.Alojamentos
            .AsNoTracking()
            .Where(a => a.DisponivelParaReserva && a.EmDestaque && a.Hotel.Ativo && a.Categoria.Ativa)
            .Select(a => a.Id)
            .ToListAsync(cancellationToken);

        if (ids.Count == 0)
            return NotFound();

        var id = ids[Random.Shared.Next(ids.Count)];
        return await ObterAlojamento(id, cancellationToken);
    }
}
