namespace RCLAPI.DTOs;

public class HotelMyHotelsDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Localidade { get; set; } = "";
    public string Morada { get; set; } = "";
    public string? Descricao { get; set; }
    public string? UrlImagem { get; set; }
    public int TotalAlojamentos { get; set; }
}
