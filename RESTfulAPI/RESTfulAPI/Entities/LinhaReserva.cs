using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RESTfulAPI.Entities;

public class LinhaReserva
{
    public int Id { get; set; }

    public int ReservaId { get; set; }
    public Reserva Reserva { get; set; } = null!;

    public int AlojamentoId { get; set; }
    public Alojamento Alojamento { get; set; } = null!;

    [Range(1, 1000)]
    public int Quantidade { get; set; }

    [Column(TypeName = "decimal(10,2)")]
    public decimal PrecoPorNoite { get; set; }

    [StringLength(120)]
    public string NomeAlojamento { get; set; } = "";

    [StringLength(120)]
    public string NomeHotel { get; set; } = "";

    [StringLength(100)]
    public string NomeCategoria { get; set; } = "";
}
