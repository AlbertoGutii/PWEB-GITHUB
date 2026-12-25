namespace RCLComum;

// Recursos visuais partilhados pelas aplicações Web e MAUI.
public static class Recursos
{
    private const string Pasta = "_content/RCLComum/images/";
    public const string SemImagem = Pasta + "sem-imagem.svg";

    public static class Icones
    {
        public const string Localizacao = Pasta + "icons/localizacao.svg";
        public const string Lupa = Pasta + "icons/lupa.svg";
        public const string Info = Pasta + "icons/info.svg";
        public static string Caminho(string nome) => $"{Pasta}icons/{nome}.svg";
    }
}
