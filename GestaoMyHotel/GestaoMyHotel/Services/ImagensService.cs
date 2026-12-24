using GestaoMyHotel.Interfaces;

namespace GestaoMyHotel.Services;

// Guarda o conteúdo das imagens na base de dados.
public class ImagensService : IImagensService
{
    public long TamanhoMaximo => 512_000;

    private const string SemImagem = "/img/noproductstrans.png";
    private static readonly string[] Extensoes = [".png", ".jpg", ".jpeg"];

    public string? Valida(string nomeFicheiro, long tamanho)
    {
        var extensao = Path.GetExtension(nomeFicheiro).ToLowerInvariant();
        if (!Extensoes.Contains(extensao))
            return "Só são aceites imagens .png, .jpg ou .jpeg.";

        if (tamanho > TamanhoMaximo)
            return $"A imagem tem {tamanho / 1024} KB. O máximo são {TamanhoMaximo / 1024} KB.";

        return null;
    }

    public async Task<byte[]> LerBytesAsync(Stream conteudo)
    {
        using var memoria = new MemoryStream();
        await conteudo.CopyToAsync(memoria);
        return memoria.ToArray();
    }

    public string Src(byte[]? imagem, string? nomeFicheiro)
    {
        if (imagem is null || imagem.Length == 0)
            return SemImagem;

        var tipo = Path.GetExtension(nomeFicheiro)?.ToLowerInvariant() == ".png"
            ? "image/png"
            : "image/jpeg";

        return $"data:{tipo};base64,{Convert.ToBase64String(imagem)}";
    }
}
