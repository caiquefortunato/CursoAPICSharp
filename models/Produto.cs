using System.ComponentModel.DataAnnotations;

namespace backend.Models;

public class Produto
{
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string Nome { get; set; } = "";

    [Required]
    public decimal Preco { get; set; }

    // Chave estrangeira
    public int CategoriaId { get; set; }

    // Navegação
    public Categoria? Categoria { get; set; }
}