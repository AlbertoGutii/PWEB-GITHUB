using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

/// <summary>Conversões de alojamentos e respetivas relações para os DTOs do catálogo.</summary>
public static class AlojamentoMapper
{
    public static AlojamentoDto ToDto(this Alojamento alojamento) => new()
    {
        Id = alojamento.Id,
        Nome = alojamento.Nome,
        Descricao = alojamento.Descricao,
        PrecoPorNoite = alojamento.PrecoPorNoite,
        Capacidade = alojamento.Capacidade,
        QuantidadeDisponivel = alojamento.QuantidadeDisponivel,
        EmDestaque = alojamento.EmDestaque,
        Imagem = alojamento.Imagem,
        Hotel = new HotelResumoDto
        {
            Id = alojamento.Hotel.Id,
            Nome = alojamento.Hotel.Nome,
            Localidade = alojamento.Hotel.Localidade,
            Morada = alojamento.Hotel.Morada
        },
        Categoria = new CategoriaAlojamentoResumoDto
        {
            Id = alojamento.Categoria.Id,
            Nome = alojamento.Categoria.Nome,
            Descricao = alojamento.Categoria.Descricao
        }
    };
}
