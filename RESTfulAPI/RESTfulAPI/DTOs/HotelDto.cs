namespace RESTfulAPI.DTOs;

/// <summary>Dados públicos de um hotel apresentados no catálogo.</summary>
public class HotelDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Localidade { get; set; } = "";
    public string Morada { get; set; } = "";
    public string? Descricao { get; set; }
    public byte[]? Imagem { get; set; }
    public int TotalAlojamentos { get; set; }
}
