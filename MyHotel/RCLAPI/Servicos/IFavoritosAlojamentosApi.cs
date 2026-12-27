namespace RCLAPI.Servicos;

/// <summary>Operações autenticadas para sincronizar os identificadores dos alojamentos favoritos.</summary>
public interface IFavoritosAlojamentosApi
{
    /// <summary>Obtém os identificadores guardados na conta do cliente.</summary>
    Task<ResultadoApi<List<int>>> ObterIdsAsync();
    /// <summary>Adiciona um alojamento aos favoritos da conta.</summary>
    Task<ResultadoApi<List<int>>> AdicionarAsync(int alojamentoId);
    /// <summary>Remove um alojamento dos favoritos da conta.</summary>
    Task<ResultadoApi<List<int>>> RemoverAsync(int alojamentoId);
    /// <summary>Junta aos favoritos da conta os identificadores válidos guardados localmente.</summary>
    Task<ResultadoApi<List<int>>> SincronizarAsync(List<int> alojamentoIds);
}