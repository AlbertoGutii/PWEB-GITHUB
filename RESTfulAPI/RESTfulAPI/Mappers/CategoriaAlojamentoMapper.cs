using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

/// <summary>Conversões de categorias de alojamento para os DTOs do catálogo.</summary>
public static class CategoriaAlojamentoMapper
{
    public static CategoriaAlojamentoDto ToDto(
        this CategoriaAlojamento categoria, int totalAlojamentos) => new()
    {
        Id = categoria.Id,
        Nome = categoria.Nome,
        Descricao = categoria.Descricao,
        TotalAlojamentos = totalAlojamentos
    };
}
