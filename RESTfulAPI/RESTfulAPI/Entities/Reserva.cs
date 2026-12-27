using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RESTfulAPI.Entities;

/// <summary>Reserva efetuada por um cliente para um intervalo de datas.</summary>
/// <remarks>Conserva os dados históricos e a data da simulação de expedição dos documentos.</remarks>
public class Reserva
{
    public int Id { get; set; }

    [Required, StringLength(24)]
    public string Numero { get; set; } = "";

    [Required, StringLength(450)]
    public string ClienteId { get; set; } = "";

    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    public DateOnly DataEntrada { get; set; }
    public DateOnly DataSaida { get; set; }

    [Required, StringLength(30)]
    public string Estado { get; set; } = EstadoReserva.AguardaPagamento;

    [Column(TypeName = "decimal(10,2)")]
    public decimal Total { get; set; }

    public DateTime? DataPagamento { get; set; }

    /// <summary>Data UTC em que a Gestão simulou a expedição dos documentos da reserva.</summary>
    public DateTime? DataExpedicaoDocumentos { get; set; }

    [StringLength(80)]
    public string? ReferenciaPagamento { get; set; }

    [StringLength(200)]
    public string NomeCliente { get; set; } = "";

    [StringLength(256)]
    public string EmailCliente { get; set; } = "";

    public ICollection<LinhaReserva> Linhas { get; set; } = [];
}
