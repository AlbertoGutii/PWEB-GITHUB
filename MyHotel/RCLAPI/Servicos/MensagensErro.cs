namespace RCLAPI.Servicos;

// Mensagens comuns para erros de comunicação, autenticação e operações MyHotels.
public static class MensagensErro
{
    public const string SemLigacao = "SEM_LIGACAO";
    public const string SemResposta = "SEM_RESPOSTA";
    public const string RespostaInvalida = "RESPOSTA_INVALIDA";

    private static readonly Dictionary<string, string> Frases = new()
    {
        [SemLigacao] = "Não foi possível contactar o MyHotels. Verifica a ligação à internet.",
        [SemResposta] = "O MyHotels está a demorar a responder. Tenta outra vez daqui a pouco.",
        [RespostaInvalida] = "O MyHotels respondeu de forma inesperada. Tenta outra vez.",
        ["NAO_AUTENTICADO"] = "A sessão terminou. Inicia sessão novamente.",
        ["SESSAO_EXPIRADA"] = "A sessão terminou. Inicia sessão novamente.",
        ["TOKEN_EXPIRADO"] = "A sessão terminou. Inicia sessão novamente.",
        ["TOKEN_INVALIDO"] = "A sessão terminou. Inicia sessão novamente.",
        ["SEM_PERMISSAO"] = "Não tens permissão para fazer isto.",
        ["NAO_ENCONTRADO"] = "Não encontrámos o que procuravas.",
        ["ALOJAMENTO_NAO_ENCONTRADO"] = "Este alojamento já não está disponível.",
        ["HOTEL_NAO_ENCONTRADO"] = "Este hotel já não está disponível.",
        ["CATEGORIA_ALOJAMENTO_NAO_ENCONTRADA"] = "Esta categoria de alojamento já não está disponível.",
        ["ERRO_INTERNO"] = "Aconteceu um erro no MyHotels. Tenta outra vez daqui a pouco."
    };

    private const string Generica = "Não foi possível concluir o pedido. Tenta outra vez.";

    public static string Traduzir(string codigo, string? detalheDaApi = null)
    {
        if (Frases.TryGetValue(codigo, out var frase))
            return frase;

        return string.IsNullOrWhiteSpace(detalheDaApi) ? Generica : detalheDaApi;
    }
}
