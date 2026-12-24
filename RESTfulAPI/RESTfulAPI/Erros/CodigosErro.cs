namespace RESTfulAPI.Erros;

// Códigos estáveis que fazem parte do contrato de erros da API MyHotels.
public static class CodigosErro
{
    // Erros gerais.
    public const string DadosInvalidos = "DADOS_INVALIDOS";
    public const string JsonInvalido = "JSON_INVALIDO";
    public const string NaoAutenticado = "NAO_AUTENTICADO";
    public const string SemPermissao = "SEM_PERMISSAO";
    public const string NaoEncontrado = "NAO_ENCONTRADO";
    public const string MetodoNaoPermitido = "METODO_NAO_PERMITIDO";
    public const string Conflito = "CONFLITO";
    public const string FormatoNaoSuportado = "FORMATO_NAO_SUPORTADO";
    public const string PedidoInvalido = "PEDIDO_INVALIDO";
    public const string ErroInterno = "ERRO_INTERNO";

    // Imagens enviadas em Base64.
    public const string ImagemInvalida = "IMAGEM_INVALIDA";
    public const string ImagemDemasiadoGrande = "IMAGEM_DEMASIADO_GRANDE";

    // Erros de gravação e autenticação.
    public const string GravacaoRecusada = "GRAVACAO_RECUSADA";
    public const string TokenExpirado = "TOKEN_EXPIRADO";
    public const string TokenInvalido = "TOKEN_INVALIDO";
    public const string CredenciaisInvalidas = "CREDENCIAIS_INVALIDAS";
    public const string SessaoExpirada = "SESSAO_EXPIRADA";
    public const string ContaPendente = "CONTA_PENDENTE";
    public const string ContaNaoEncontrada = "CONTA_NAO_ENCONTRADA";
    public const string EmailRepetido = "EMAIL_REPETIDO";
    public const string PasswordFraca = "PASSWORD_FRACA";
}
