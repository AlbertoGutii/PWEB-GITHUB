namespace RESTfulAPI.DTOs;

/// <summary>Dados de uma reserva pertencente ao cliente autenticado.</summary>
public class ReservaDto
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public DateTime DataCriacao { get; set; }
    public DateOnly DataEntrada { get; set; }
    public DateOnly DataSaida { get; set; }
    public string Estado { get; set; } = "";
    public decimal Total { get; set; }
    public DateTime? DataPagamento { get; set; }
    public List<LinhaReservaDto> Linhas { get; set; } = [];
}
