using backend.Models;

namespace backend.DTOs;

public class ProdutoResponseDTO
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";
    public decimal Preco { get; set; }
    public CategoriaResponseDTO? Categoria { get; set; }
}