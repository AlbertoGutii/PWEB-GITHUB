using System.ComponentModel.DataAnnotations;

namespace GestaoLoja.Entities;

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
