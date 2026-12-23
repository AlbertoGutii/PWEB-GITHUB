using System.ComponentModel.DataAnnotations;

namespace GestaoMyHotel.Entities;

// Representa um hotel ou aparthotel registado na plataforma.
// Um hotel pode disponibilizar vários alojamentos.
public class Hotel
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Nome { get; set; } = "";

    [Required, StringLength(180)]
    public string Localidade { get; set; } = "";

    [StringLength(250)]
    public string Morada { get; set; } = "";

    [StringLength(1000)]
    public string? Descricao { get; set; }

    [StringLength(200)]
    public string? UrlImagem { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<Alojamento> Alojamentos { get; set; } = [];
}
