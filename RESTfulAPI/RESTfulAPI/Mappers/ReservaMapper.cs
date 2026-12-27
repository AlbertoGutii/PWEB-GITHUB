using RESTfulAPI.DTOs;
using RESTfulAPI.Entities;

namespace RESTfulAPI.Mappers;

/// <summary>Conversões de reservas e das respetivas linhas para DTOs.</summary>
public static class ReservaMapper
{
    public static ReservaDto ToDto(this Reserva reserva) => new()
    {
        Id = reserva.Id,
        Numero = reserva.Numero,
        DataCriacao = reserva.DataCriacao,
        DataEntrada = reserva.DataEntrada,
        DataSaida = reserva.DataSaida,
        Estado = reserva.Estado,
        Total = reserva.Total,
        DataPagamento = reserva.DataPagamento,
        DataExpedicaoDocumentos = reserva.DataExpedicaoDocumentos,
        Linhas = reserva.Linhas.Select(l => l.ToDto()).ToList()
    };

    public static LinhaReservaDto ToDto(this LinhaReserva linha) => new()
    {
        Id = linha.Id,
        NomeAlojamento = linha.NomeAlojamento,
        NomeHotel = linha.NomeHotel,
        NomeCategoria = linha.NomeCategoria,
        Quantidade = linha.Quantidade,
        PrecoPorNoite = linha.PrecoPorNoite
    };
}
