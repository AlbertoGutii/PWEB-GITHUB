namespace RCLAPI.Servicos;

public class FavoritosAlojamentosApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao)
    : ApiClienteBase(fabrica, sessao), IFavoritosAlojamentosApi
{
    // Consulta os identificadores usados para inicializar e sincronizar o estado local.
    public Task<ResultadoApi<List<int>>> ObterIdsAsync() =>
        GetAsync<List<int>>("api/myhotels/favoritos/ids");
    public Task<ResultadoApi<List<int>>> AdicionarAsync(int id) =>
        PutAsync<List<int>>($"api/myhotels/favoritos/{id}", null);
    public Task<ResultadoApi<List<int>>> RemoverAsync(int id) =>
        DeleteAsync<List<int>>($"api/myhotels/favoritos/{id}");
    public Task<ResultadoApi<List<int>>> SincronizarAsync(List<int> ids) =>
        PostAsync<List<int>>("api/myhotels/favoritos/sincronizar", ids);
}