namespace RCLAPI.DTOs;

public class HotelMyHotelsDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Localidade { get; set; } = "";
    public string Morada { get; set; } = "";
    public string? Descricao { get; set; }

    // A API envia os bytes em Base64 no JSON; o System.Text.Json converte-os para byte[].
    public byte[]? Imagem { get; set; }

    public int TotalAlojamentos { get; set; }
}
