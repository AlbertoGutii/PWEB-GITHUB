using System.Globalization;
using RCLAPI.DTOs;

namespace RCLCompras;

// Formatos comuns para valores e datas apresentados nas reservas MyHotels.
public static class Formatos
{
    private static readonly CultureInfo Portugues = CultureInfo.GetCultureInfo("pt-PT");

    public static string Euros(decimal valor) => valor.ToString("0.00", Portugues) + " €";

    public static string Quando(DateTime utc) =>
        DateTime.SpecifyKind(utc, DateTimeKind.Utc).ToLocalTime().ToString("dd/MM/yyyy HH:mm", Portugues);

    public static string Morada(MoradaDto m) => string.Join(", ",
        new[] { m.Rua, m.Localidade, $"{m.CodigoPostal} {m.Cidade}".Trim(), m.Pais }
            .Where(parte => !string.IsNullOrWhiteSpace(parte)));
}
