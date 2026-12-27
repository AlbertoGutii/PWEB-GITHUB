using RCLAPI.DTOs;

namespace RCLAPI.Servicos;

/// <summary>Favoritos locais para visitantes e sincronizados com a conta após autenticação.</summary>
public sealed class FavoritosAlojamentosEstado : IFavoritosAlojamentosEstado, IDisposable
{
    private const string ChaveLocal = "myhotels.alojamentos.favoritos";
    private readonly IArmazenamentoLocal armazenamento;
    private readonly IFavoritosAlojamentosApi api;
    private readonly IMyHotelsApi catalogo;
    private readonly ISessaoUtilizador sessao;
    private HashSet<int> ids = [];
    private bool naConta;
    private Task? carregamento;

    public event Action? Mudou;
    public int Total => ids.Count;

    public FavoritosAlojamentosEstado(IArmazenamentoLocal armazenamento,
        IFavoritosAlojamentosApi api, IMyHotelsApi catalogo, ISessaoUtilizador sessao)
    {
        this.armazenamento = armazenamento;
        this.api = api;
        this.catalogo = catalogo;
        this.sessao = sessao;
        sessao.Mudou += Recarregar;
    }

    public Task CarregarAsync() => carregamento ??= LerAsync();

    // Escolhe a origem dos favoritos: armazenamento local para visitantes ou API para clientes autenticados.
    private async Task LerAsync()
    {
        naConta = await sessao.ObterTokenAsync() is not null;
        if (!naConta)
            ids = await armazenamento.LerAsync<HashSet<int>>(ChaveLocal) ?? [];
        else
        {
            var locais = await armazenamento.LerAsync<HashSet<int>>(ChaveLocal) ?? [];
            var resposta = locais.Count > 0
                ? await api.SincronizarAsync(locais.ToList())
                : await api.ObterIdsAsync();
            if (resposta.Sucesso)
            {
                ids = (resposta.Dados ?? []).ToHashSet();
                if (locais.Count > 0) await armazenamento.ApagarAsync(ChaveLocal);
            }
        }
        Mudou?.Invoke();
    }

    public bool EFavorito(int id) => ids.Contains(id);

    // Adiciona ou remove um favorito na origem adequada e notifica os componentes interessados.
    public async Task<ResultadoApi<bool>> AlternarAsync(int id)
    {
        await CarregarAsync();
        if (!naConta)
        {
            if (!ids.Add(id)) ids.Remove(id);
            await armazenamento.GuardarAsync(ChaveLocal, ids);
            Mudou?.Invoke();
            return ResultadoApi<bool>.Ok(ids.Contains(id));
        }

        var resposta = ids.Contains(id)
            ? await api.RemoverAsync(id)
            : await api.AdicionarAsync(id);
        if (!resposta.Sucesso)
            return ResultadoApi<bool>.Falha(resposta.Codigo!, resposta.Mensagem!);
        ids = (resposta.Dados ?? []).ToHashSet();
        Mudou?.Invoke();
        return ResultadoApi<bool>.Ok(ids.Contains(id));
    }

    // Resolve os identificadores guardados para os dados completos apresentados na página de favoritos.
    public async Task<ResultadoApi<List<AlojamentoMyHotelsDto>>> ObterAlojamentosAsync()
    {
        await CarregarAsync();
        if (ids.Count == 0) return ResultadoApi<List<AlojamentoMyHotelsDto>>.Ok([]);
        var resposta = await catalogo.ObterAlojamentosAsync();
        if (!resposta.Sucesso) return resposta;
        return ResultadoApi<List<AlojamentoMyHotelsDto>>.Ok(
            (resposta.Dados ?? []).Where(a => ids.Contains(a.Id)).ToList());
    }

    private void Recarregar() { carregamento = null; _ = CarregarAsync(); }
    public void Dispose() => sessao.Mudou -= Recarregar;
}