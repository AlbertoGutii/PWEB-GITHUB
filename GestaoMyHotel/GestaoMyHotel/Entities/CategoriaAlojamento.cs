using System.ComponentModel.DataAnnotations;

namespace GestaoMyHotel.Entities;

// Categoria usada para agrupar alojamentos nos filtros e carrosséis da página.
public class CategoriaAlojamento
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nome { get; set; } = "";

    [StringLength(500)]
    public string? Descricao { get; set; }

    public int Ordem { get; set; }

    public bool Ativa { get; set; } = true;

    public ICollection<Alojamento> Alojamentos { get; set; } = [];
}
