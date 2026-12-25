namespace RESTfulAPI.DTOs;

/// <summary>Identificação resumida de uma categoria associada a um alojamento.</summary>
public class CategoriaAlojamentoResumoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
}
