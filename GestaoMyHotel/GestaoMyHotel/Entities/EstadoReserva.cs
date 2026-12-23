namespace GestaoMyHotel.Entities;

// Estados possíveis de uma reserva, definidos num único sítio para evitar erros de escrita.
public static class EstadoReserva
{
    public const string AguardaPagamento = "AguardaPagamento";
    public const string Paga = "Paga";
    public const string Confirmada = "Confirmada";
    public const string Rejeitada = "Rejeitada";
    public const string Cancelada = "Cancelada";
}
