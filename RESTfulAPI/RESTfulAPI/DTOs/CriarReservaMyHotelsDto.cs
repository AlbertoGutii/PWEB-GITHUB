using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.DTOs;

public class CriarReservaMyHotelsDto
{
    [Range(1, int.MaxValue, ErrorMessage = "Selecione um alojamento válido.")]
    public int AlojamentoId { get; set; }

    [Range(1, 20, ErrorMessage = "A quantidade deve estar entre 1 e 20.")]
    public int Quantidade { get; set; }

    public DateOnly DataEntrada { get; set; }
    public DateOnly DataSaida { get; set; }
}
