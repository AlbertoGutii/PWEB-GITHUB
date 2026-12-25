namespace RESTfulAPI.DTOs;

/// <summary>Identificação resumida de um hotel associado a um alojamento.</summary>
public class HotelResumoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Localidade { get; set; } = "";
    public string? Morada { get; set; }
}
