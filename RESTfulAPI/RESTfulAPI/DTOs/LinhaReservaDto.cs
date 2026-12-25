namespace RESTfulAPI.DTOs;

/// <summary>Linha de alojamento incluída numa reserva.</summary>
public class LinhaReservaDto
{
    public int Id { get; set; }
    public string NomeAlojamento { get; set; } = "";
    public string NomeHotel { get; set; } = "";
    public string NomeCategoria { get; set; } = "";
    public int Quantidade { get; set; }
    public decimal PrecoPorNoite { get; set; }
}
