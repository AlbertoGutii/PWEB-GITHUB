using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public interface IMyHotelsApi
{
    Task<ResultadoApi<List<HotelMyHotelsDto>>> ObterHoteisAsync();
    Task<ResultadoApi<List<AlojamentoMyHotelsDto>>> ObterAlojamentosAsync(int? hotelId = null, int? categoriaId = null);
    Task<ResultadoApi<AlojamentoMyHotelsDto>> ObterDestaqueAsync();
}
