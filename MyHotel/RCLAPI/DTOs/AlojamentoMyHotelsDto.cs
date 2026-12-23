namespace RCLAPI.DTOs;

public class AlojamentoMyHotelsDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Descricao { get; set; } = "";
    public decimal PrecoPorNoite { get; set; }
    public int Capacidade { get; set; }
    public int QuantidadeDisponivel { get; set; }
    public bool EmDestaque { get; set; }
    public string? UrlImagem { get; set; }
    public HotelResumoDto Hotel { get; set; } = new();
    public CategoriaAlojamentoResumoDto Categoria { get; set; } = new();
}

public class HotelResumoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public string Localidade { get; set; } = "";
}

public class CategoriaAlojamentoResumoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
}
