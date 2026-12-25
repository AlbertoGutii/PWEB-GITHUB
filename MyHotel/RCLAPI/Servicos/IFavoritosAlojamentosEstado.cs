using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public interface IFavoritosAlojamentosEstado
{
    event Action? Mudou;
    int Total { get; }
    Task CarregarAsync();
    bool EFavorito(int alojamentoId);
    Task<ResultadoApi<bool>> AlternarAsync(int alojamentoId);
    Task<ResultadoApi<List<AlojamentoMyHotelsDto>>> ObterAlojamentosAsync();
}