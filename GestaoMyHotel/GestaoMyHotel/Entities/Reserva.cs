using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestaoMyHotel.Entities;

// Reserva efetuada por um cliente para um intervalo de datas.
// O preço e os dados do cliente ficam guardados para manter o histórico.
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

    // Data em que a emissão/envio dos documentos da reserva foi simulado.
    public DateTime? DataExpedicaoDocumentos { get; set; }

    [StringLength(80)]
    public string? ReferenciaPagamento { get; set; }

    [StringLength(200)]
    public string NomeCliente { get; set; } = "";

    [StringLength(256)]
    public string EmailCliente { get; set; } = "";

    public ICollection<LinhaReserva> Linhas { get; set; } = [];
}
