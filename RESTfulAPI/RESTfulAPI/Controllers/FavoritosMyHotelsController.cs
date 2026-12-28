using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RESTfulAPI.Autenticacao;
using RESTfulAPI.Data;
using RESTfulAPI.Mappers;

namespace RESTfulAPI.Controllers;

[ApiController]
[Route("api/myhotels/favoritos")]
[Authorize(Roles = Perfis.Cliente)]
public class FavoritosMyHotelsController(AppDbContext db) : ControllerBase
{
    private const string Fornecedor = "MyHotels";
    private const string Chave = "AlojamentosFavoritos";

    /// <summary>
    /// Devolve os dados completos dos alojamentos favoritos do cliente autenticado,
    /// incluindo hotel, categoria, preço, capacidade e imagem.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> Obter(CancellationToken ct)
    {
        var userId = ObterClienteId();
        if (userId is null) return Unauthorized();

        var ids = await LerIdsAsync(userId, ct);
        if (ids.Count == 0) return Ok(Array.Empty<int>());

        var alojamentos = await db.Alojamentos
            .AsNoTracking()
            .Where(a => ids.Contains(a.Id) &&
                a.DisponivelParaReserva && a.Hotel.Ativo && a.Categoria.Ativa)
            .Include(a => a.Hotel)
            .Include(a => a.Categoria)
            .OrderBy(a => a.Hotel.Nome)
            .ThenBy(a => a.Nome)
            .ToListAsync(ct);

        return Ok(alojamentos.Select(a => a.ToDto()).ToList());
    }

    /// <summary>Devolve apenas os identificadores, para sincronização do estado dos favoritos.</summary>
    [HttpGet("ids")]
    public async Task<IActionResult> ObterIds(CancellationToken ct)
    {
        var userId = ObterClienteId();
        return userId is null ? Unauthorized() : Ok((await LerIdsAsync(userId, ct)).Order().ToList());
    }

    /// <summary>Adiciona um alojamento disponível aos favoritos do cliente autenticado.</summary>
    [HttpPut("{alojamentoId:int}")]
    public async Task<IActionResult> Adicionar(int alojamentoId, CancellationToken ct)
    {
        var userId = ObterClienteId();
        if (userId is null) return Unauthorized();
        var existe = await db.Alojamentos.AnyAsync(a => a.Id == alojamentoId &&
            a.DisponivelParaReserva && a.Hotel.Ativo && a.Categoria.Ativa, ct);
        if (!existe) return Problem(detail: "O alojamento não existe ou não está disponível.", statusCode: StatusCodes.Status404NotFound);
        var ids = await LerIdsAsync(userId, ct);
        if (ids.Add(alojamentoId)) await GuardarIdsAsync(userId, ids, ct);
        return Ok(ids.Order().ToList());
    }

    /// <summary>Remove um alojamento dos favoritos do cliente autenticado.</summary>
    [HttpDelete("{alojamentoId:int}")]
    public async Task<IActionResult> Remover(int alojamentoId, CancellationToken ct)
    {
        var userId = ObterClienteId();
        if (userId is null) return Unauthorized();
        var ids = await LerIdsAsync(userId, ct);
        if (ids.Remove(alojamentoId)) await GuardarIdsAsync(userId, ids, ct);
        return Ok(ids.Order().ToList());
    }

    /// <summary>Importa favoritos locais válidos sem eliminar os favoritos já associados à conta.</summary>
    [HttpPost("sincronizar")]
    public async Task<IActionResult> Sincronizar([FromBody] List<int> alojamentoIds, CancellationToken ct)
    {
        var userId = ObterClienteId();
        if (userId is null) return Unauthorized();
        var pretendidos = alojamentoIds.Where(id => id > 0).ToHashSet();
        var validos = await db.Alojamentos.Where(a => pretendidos.Contains(a.Id) &&
            a.DisponivelParaReserva && a.Hotel.Ativo && a.Categoria.Ativa)
            .Select(a => a.Id).ToListAsync(ct);
        var ids = await LerIdsAsync(userId, ct);
        ids.UnionWith(validos);
        await GuardarIdsAsync(userId, ids, ct);
        return Ok(ids.Order().ToList());
    }

    // Lê os identificadores serializados na tabela de tokens do Identity.
    private async Task<HashSet<int>> LerIdsAsync(string userId, CancellationToken ct)
    {
        var token = await db.UserTokens.AsNoTracking().SingleOrDefaultAsync(t =>
            t.UserId == userId && t.LoginProvider == Fornecedor && t.Name == Chave, ct);
        if (string.IsNullOrWhiteSpace(token?.Value)) return [];
        try { return JsonSerializer.Deserialize<HashSet<int>>(token.Value) ?? []; }
        catch (JsonException) { return []; }
    }

    // Persiste o conjunto atualizado, removendo o registo quando deixa de haver favoritos.
    private async Task GuardarIdsAsync(string userId, HashSet<int> ids, CancellationToken ct)
    {
        var token = await db.UserTokens.SingleOrDefaultAsync(t =>
            t.UserId == userId && t.LoginProvider == Fornecedor && t.Name == Chave, ct);
        if (ids.Count == 0)
        {
            if (token is not null) db.UserTokens.Remove(token);
        }
        else if (token is null)
        {
            db.UserTokens.Add(new IdentityUserToken<string> {
                UserId = userId, LoginProvider = Fornecedor, Name = Chave,
                Value = JsonSerializer.Serialize(ids.Order().ToArray())
            });
        }
        else token.Value = JsonSerializer.Serialize(ids.Order().ToArray());
        await db.SaveChangesAsync(ct);
    }

    private string? ObterClienteId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
}
