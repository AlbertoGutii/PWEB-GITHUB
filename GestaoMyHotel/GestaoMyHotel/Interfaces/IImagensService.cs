namespace GestaoMyHotel.Interfaces;

// Serviço comum para validar, ler e apresentar imagens.
public interface IImagensService
{
    long TamanhoMaximo { get; }
    string? Valida(string nomeFicheiro, long tamanho);
    Task<byte[]> LerBytesAsync(Stream conteudo);
    string Src(byte[]? imagem, string? nomeFicheiro);
}
