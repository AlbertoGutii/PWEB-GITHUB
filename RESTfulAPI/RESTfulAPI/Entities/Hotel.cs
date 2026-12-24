using System.ComponentModel.DataAnnotations;

namespace RESTfulAPI.Entities;

// Representa um hotel ou aparthotel registado na plataforma.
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

    // Nome original do ficheiro selecionado no projeto de gestão.
    [StringLength(200)]
    public string? UrlImagem { get; set; }

    // Conteúdo da imagem guardado na base de dados.
    public byte[]? Imagem { get; set; }

    public bool Ativo { get; set; } = true;

    public ICollection<Alojamento> Alojamentos { get; set; } = [];
}
