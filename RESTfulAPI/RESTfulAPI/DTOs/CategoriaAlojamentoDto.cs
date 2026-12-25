namespace RESTfulAPI.DTOs;

/// <summary>Categoria visível no catálogo público.</summary>
public class CategoriaAlojamentoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public int TotalAlojamentos { get; set; }
}
