namespace RCLAPI.DTOs;

public class CriarReservaMyHotelsDto
{
    public List<LinhaCriarReservaMyHotelsDto> Linhas { get; set; } = [];
    public DateOnly DataEntrada { get; set; }
    public DateOnly DataSaida { get; set; }
}

public class LinhaCriarReservaMyHotelsDto
{
    public int AlojamentoId { get; set; }
    public int Quantidade { get; set; } = 1;
}

public class ReservaMyHotelsDto
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public DateTime DataCriacao { get; set; }
    public DateOnly DataEntrada { get; set; }
    public DateOnly DataSaida { get; set; }
    public string Estado { get; set; } = "";
    public decimal Total { get; set; }
    public DateTime? DataPagamento { get; set; }
    /// <summary>Data UTC da expedição simulada dos documentos, quando já tiver ocorrido.</summary>
    public DateTime? DataExpedicaoDocumentos { get; set; }
    public List<LinhaReservaMyHotelsDto> Linhas { get; set; } = [];
}

public class LinhaReservaMyHotelsDto
{
    public int Id { get; set; }
    public string NomeAlojamento { get; set; } = "";
    public string NomeHotel { get; set; } = "";
    public string NomeCategoria { get; set; } = "";
    public int Quantidade { get; set; }
    public decimal PrecoPorNoite { get; set; }
}

public class ReservaCriadaMyHotelsDto
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public DateOnly DataEntrada { get; set; }
    public DateOnly DataSaida { get; set; }
    public string Estado { get; set; } = "";
    public decimal Total { get; set; }
}

public class PagamentoSimuladoMyHotelsDto
{
    public int Id { get; set; }
    public string Numero { get; set; } = "";
    public string Estado { get; set; } = "";
    public DateTime? DataPagamento { get; set; }
    public string? ReferenciaPagamento { get; set; }
    public string Mensagem { get; set; } = "";
}