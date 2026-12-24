using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RESTfulAPI.Entities;

// Unidade que pode ser reservada, associada a um hotel e a uma categoria.
public class Alojamento
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nome { get; set; } = "";

    [Required, StringLength(1500)]
    public string Descricao { get; set; } = "";

    [Column(TypeName = "decimal(10,2)")]
    [Range(0.01, 99999999.99)]
    public decimal PrecoPorNoite { get; set; }

    [Range(1, 1000)]
    public int Capacidade { get; set; }

    [Range(0, 10000)]
    public int QuantidadeDisponivel { get; set; }

    public bool DisponivelParaReserva { get; set; } = true;

    public bool EmDestaque { get; set; }

    // Nome original do ficheiro selecionado no projeto de gestão.
    [StringLength(200)]
    public string? UrlImagem { get; set; }

    // Conteúdo da imagem guardado na base de dados.
    public byte[]? Imagem { get; set; }

    public int HotelId { get; set; }
    public Hotel Hotel { get; set; } = null!;

    public int CategoriaAlojamentoId { get; set; }
    public CategoriaAlojamento Categoria { get; set; } = null!;

    public ICollection<LinhaReserva> LinhasReserva { get; set; } = [];
}
