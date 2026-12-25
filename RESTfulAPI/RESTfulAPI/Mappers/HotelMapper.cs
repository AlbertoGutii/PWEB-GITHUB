using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

/// <summary>Conversões de hotéis para os DTOs do catálogo.</summary>
public static class HotelMapper
{
    public static HotelDto ToDto(this Hotel hotel, int totalAlojamentos) => new()
    {
        Id = hotel.Id,
        Nome = hotel.Nome,
        Localidade = hotel.Localidade,
        Morada = hotel.Morada,
        Descricao = hotel.Descricao,
        Imagem = hotel.Imagem,
        TotalAlojamentos = totalAlojamentos
    };
}
