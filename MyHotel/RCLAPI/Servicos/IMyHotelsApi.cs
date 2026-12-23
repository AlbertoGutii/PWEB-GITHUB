using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public interface IMyHotelsApi
{
    Task<ResultadoApi<List<HotelMyHotelsDto>>> ObterHoteisAsync();
    Task<ResultadoApi<List<AlojamentoMyHotelsDto>>> ObterAlojamentosAsync(int? hotelId = null, int? categoriaId = null);
    Task<ResultadoApi<AlojamentoMyHotelsDto>> ObterAlojamentoAsync(int id);
    Task<ResultadoApi<AlojamentoMyHotelsDto>> ObterDestaqueAsync();
    Task<ResultadoApi<List<ReservaMyHotelsDto>>> ObterMinhasReservasAsync();
    Task<ResultadoApi<ReservaCriadaMyHotelsDto>> CriarReservaAsync(CriarReservaMyHotelsDto reserva);
    Task<ResultadoApi<PagamentoSimuladoMyHotelsDto>> ConfirmarPagamentoAsync(int reservaId);
}
