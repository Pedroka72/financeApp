using FinanceApp.Core.Entities;
using FinanceApp.Infrastructure.Data;
using FinanceApp.API.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly FinanceContext _context;

    public CategoriasController(FinanceContext context)
    {
        _context = context;
    }

    // GET: api/Categorias
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaReadDTO>>> GetCategorias()
    {
        var categorias = await _context.Categorias
            .Select(c => new CategoriaReadDTO
            {
                Id = c.Id,
                Nome = c.Nome
            })
            .ToListAsync();

        return Ok(categorias);
    }

    // GET: api/Categorias/5
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoriaReadDTO>> GetCategoria(int id)
    {
        var categoria = await _context.Categorias
            .Select(c => new CategoriaReadDTO
            {
                Id = c.Id,
                Nome = c.Nome
            })
            .FirstOrDefaultAsync(c => c.Id == id);

        if (categoria == null)
            return NotFound();

        return Ok(categoria);
    }

    // POST: api/Categorias
    [HttpPost]
    public async Task<ActionResult<CategoriaReadDTO>> PostCategoria([FromBody] CategoriaCreateDTO dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Nome))
            return BadRequest(new { message = "O nome da categoria é obrigatório." });

        var categoria = new Categoria
        {
            Nome = dto.Nome
        };

        _context.Categorias.Add(categoria);
        await _context.SaveChangesAsync();

        var readDto = new CategoriaReadDTO
        {
            Id = categoria.Id,
            Nome = categoria.Nome
        };

        return CreatedAtAction(nameof(GetCategoria), new { id = categoria.Id }, readDto);
    }

    // PUT: api/Categorias/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutCategoria(int id, [FromBody] CategoriaCreateDTO dto)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null)
            return NotFound();

        categoria.Nome = dto.Nome;
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Categorias/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategoria(int id)
    {
        var categoria = await _context.Categorias.FindAsync(id);
        if (categoria == null)
            return NotFound();

        _context.Categorias.Remove(categoria);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
