using backend.Data;
using backend.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.DTOs;

namespace backend.Controllers;

[ApiController]
[Route("[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriasController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaResponseDTO>>> GetTodas()
    {
        var categorias = await _context.Categorias
            .Select(c => new CategoriaResponseDTO {
                Id = c.Id,
                Nome = c.Nome
            })
            .ToListAsync();
        return Ok(categorias);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CategoriaResponseDTO>> GetPorId(int id)
    {
        var cat = await _context.Categorias.FindAsync(id);
        if (cat is null) return NotFound();
        var dto = new CategoriaResponseDTO {
            Id = cat.Id,
            Nome = cat.Nome
        };
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult> Criar(CategoriaCreateDTO nova)
    {
        var categoria = new Categoria {
            Nome = nova.Nome
        };
        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();
        return Created($"/categorias/{categoria.Id}", new { categoria.Id });
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Atualizar(int id, CategoriaCreateDTO dados)
    {
        var cat = await _context.Categorias.FindAsync(id);
        if (cat is null) return NotFound();
        cat.Nome = dados.Nome;
        await _context.SaveChangesAsync();
        return Ok(new { cat.Id });
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Remover(int id)
    {
        var cat = await _context.Categorias.FindAsync(id);
        if (cat is null) return NotFound();

        _context.Categorias.Remove(cat);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}