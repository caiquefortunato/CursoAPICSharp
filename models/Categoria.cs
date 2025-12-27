namespace backend.Models;

public class Categoria
{
    public int Id { get; set; }
    public string Nome { get; set; } = "";

    // Relação 1:N — uma categoria tem muitos produtos
    public List<Produto> Produtos { get; set; } = new();
}