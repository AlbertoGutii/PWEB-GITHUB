using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public class MyHotelsApi(IHttpClientFactory fabrica, ISessaoUtilizador sessao) : ApiClienteBase(fabrica, sessao), IMyHotelsApi
{
    // Encaminha as operações do catálogo e das reservas para os endpoints correspondentes da API.
    public Task<ResultadoApi<List<HotelMyHotelsDto>>> ObterHoteisAsync() =>
        GetAsync<List<HotelMyHotelsDto>>("api/myhotels/hoteis");

    // Constrói a query string apenas com os filtros que foram efetivamente selecionados.
    public Task<ResultadoApi<List<AlojamentoMyHotelsDto>>> ObterAlojamentosAsync(int? hotelId = null, int? categoriaId = null)
    {
        var parametros = new List<string>();
        if (hotelId.HasValue) parametros.Add($"hotelId={hotelId.Value}");
        if (categoriaId.HasValue) parametros.Add($"categoriaId={categoriaId.Value}");
        var query = parametros.Count == 0 ? "" : "?" + string.Join("&", parametros);
        return GetAsync<List<AlojamentoMyHotelsDto>>("api/myhotels/alojamentos" + query);
    }

    public Task<ResultadoApi<AlojamentoMyHotelsDto>> ObterAlojamentoAsync(int id) =>
        GetAsync<AlojamentoMyHotelsDto>($"api/myhotels/alojamentos/{id}");

    public Task<ResultadoApi<AlojamentoMyHotelsDto>> ObterDestaqueAsync() =>
        GetAsync<AlojamentoMyHotelsDto>("api/myhotels/destaque");

    public Task<ResultadoApi<List<ReservaMyHotelsDto>>> ObterMinhasReservasAsync() =>
        GetAsync<List<ReservaMyHotelsDto>>("api/myhotels/reservas/minhas");

    public Task<ResultadoApi<ReservaCriadaMyHotelsDto>> CriarReservaAsync(CriarReservaMyHotelsDto reserva) =>
        PostAsync<ReservaCriadaMyHotelsDto>("api/myhotels/reservas", reserva);

    public Task<ResultadoApi<PagamentoSimuladoMyHotelsDto>> ConfirmarPagamentoAsync(int reservaId) =>
        PostAsync<PagamentoSimuladoMyHotelsDto>($"api/myhotels/reservas/{reservaId}/pagamento-simulado", null);
}
