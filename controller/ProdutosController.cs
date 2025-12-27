using backend.Data;
using backend.Models;
using backend.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace backend.Controllers;

[ApiController]
[Route("[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ProdutosController(AppDbContext context)
    {
        _context = context;
    }

    // GET /produtos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdutoResponseDTO>>> GetTodos()
    {
        var produtos = await _context.Produtos
            .Include(p => p.Categoria)
            .Select(p => new ProdutoResponseDTO {
                Id = p.Id,
                Nome = p.Nome,
                Preco = p.Preco,
                Categoria = p.Categoria == null ? null : new CategoriaResponseDTO {
                    Id = p.Categoria.Id,
                    Nome = p.Categoria.Nome
                }
            })
            .ToListAsync();
        return Ok(produtos);
    }

    // GET /produtos/{id}
    [HttpGet("{id}")]
    public async Task<ActionResult<ProdutoResponseDTO>> GetPorId(int id)
    {
        var produto = await _context.Produtos
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
        if (produto is null)
            return NotFound();
        var dto = new ProdutoResponseDTO {
            Id = produto.Id,
            Nome = produto.Nome,
            Preco = produto.Preco,
            Categoria = produto.Categoria == null ? null : new CategoriaResponseDTO {
                Id = produto.Categoria.Id,
                Nome = produto.Categoria.Nome
            }
        };
        return Ok(dto);
    }

    // POST /produtos
    [HttpPost]
    public async Task<ActionResult> Criar(ProdutoCreateDTO novo)
    {
        var produto = new Produto {
            Nome = novo.Nome,
            Preco = novo.Preco,
            CategoriaId = novo.CategoriaId
        };
        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync();
        return Created($"/produtos/{produto.Id}", new { produto.Id });
    }

    // PUT /produtos/{id}
    [HttpPut("{id}")]
    public async Task<ActionResult> Atualizar(int id, ProdutoCreateDTO dados)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto is null)
            return NotFound();
        produto.Nome = dados.Nome;
        produto.Preco = dados.Preco;
        produto.CategoriaId = dados.CategoriaId;
        await _context.SaveChangesAsync();
        return Ok(new { produto.Id });
    }

    // DELETE /produtos/{id}
    [HttpDelete("{id}")]
    public async Task<ActionResult> Remover(int id)
    {
        var produto = await _context.Produtos.FindAsync(id);
        if (produto is null)
            return NotFound();

        _context.Produtos.Remove(produto);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}