using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

public class MyHotelsApi(IHttpClientFactory fabrica) : ApiClienteBase(fabrica), IMyHotelsApi
{
    public Task<ResultadoApi<List<HotelMyHotelsDto>>> ObterHoteisAsync() =>
        GetAsync<List<HotelMyHotelsDto>>("api/myhotels/hoteis");

    public Task<ResultadoApi<List<AlojamentoMyHotelsDto>>> ObterAlojamentosAsync(int? hotelId = null, int? categoriaId = null)
    {
        var parametros = new List<string>();
        if (hotelId.HasValue) parametros.Add($"hotelId={hotelId.Value}");
        if (categoriaId.HasValue) parametros.Add($"categoriaId={categoriaId.Value}");
        var query = parametros.Count == 0 ? "" : "?" + string.Join("&", parametros);
        return GetAsync<List<AlojamentoMyHotelsDto>>("api/myhotels/alojamentos" + query);
    }

    public Task<ResultadoApi<AlojamentoMyHotelsDto>> ObterDestaqueAsync() =>
        GetAsync<AlojamentoMyHotelsDto>("api/myhotels/destaque");
}
