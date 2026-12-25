namespace RCLAPI.Servicos;

public interface IFavoritosAlojamentosApi
{
    Task<ResultadoApi<List<int>>> ObterIdsAsync();
    Task<ResultadoApi<List<int>>> AdicionarAsync(int alojamentoId);
    Task<ResultadoApi<List<int>>> RemoverAsync(int alojamentoId);
    Task<ResultadoApi<List<int>>> SincronizarAsync(List<int> alojamentoIds);
}