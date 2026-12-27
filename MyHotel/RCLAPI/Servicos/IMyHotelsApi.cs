using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

/// <summary>Operações do catálogo público e do fluxo de reservas disponibilizadas pela RESTfulAPI.</summary>
public interface IMyHotelsApi
{
    /// <summary>Obtém os hotéis ativos apresentados na página inicial.</summary>
    Task<ResultadoApi<List<HotelMyHotelsDto>>> ObterHoteisAsync();
    /// <summary>Obtém alojamentos, com filtros opcionais por hotel e categoria.</summary>
    Task<ResultadoApi<List<AlojamentoMyHotelsDto>>> ObterAlojamentosAsync(int? hotelId = null, int? categoriaId = null);
    /// <summary>Obtém os detalhes de um alojamento pelo identificador.</summary>
    Task<ResultadoApi<AlojamentoMyHotelsDto>> ObterAlojamentoAsync(int id);
    /// <summary>Obtém o alojamento escolhido para a área de destaque.</summary>
    Task<ResultadoApi<AlojamentoMyHotelsDto>> ObterDestaqueAsync();
    /// <summary>Obtém o histórico de reservas do cliente autenticado.</summary>
    Task<ResultadoApi<List<ReservaMyHotelsDto>>> ObterMinhasReservasAsync();
    /// <summary>Cria uma reserva com uma ou várias linhas de alojamento do mesmo hotel.</summary>
    Task<ResultadoApi<ReservaCriadaMyHotelsDto>> CriarReservaAsync(CriarReservaMyHotelsDto reserva);
    /// <summary>Solicita à API o registo do pagamento simulado da reserva indicada.</summary>
    Task<ResultadoApi<PagamentoSimuladoMyHotelsDto>> ConfirmarPagamentoAsync(int reservaId);
}
