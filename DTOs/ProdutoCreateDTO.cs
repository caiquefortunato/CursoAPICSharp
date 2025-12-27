namespace backend.DTOs;

public class ProdutoCreateDTO
{
    public string Nome { get; set; } = "";
    public decimal Preco { get; set; }
    public int CategoriaId { get; set; }
}