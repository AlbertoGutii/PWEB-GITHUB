namespace RESTfulAPI.DTOs;

/// <summary>Alojamento apresentado no catálogo público.</summary>
public class AlojamentoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";
    public decimal PrecoPorNoite { get; set; }
    public int Capacidade { get; set; }
    public int QuantidadeDisponivel { get; set; }
    public bool EmDestaque { get; set; }
    public byte[]? Imagem { get; set; }
    public HotelResumoDto Hotel { get; set; } = new();
    public CategoriaAlojamentoResumoDto Categoria { get; set; } = new();
}
