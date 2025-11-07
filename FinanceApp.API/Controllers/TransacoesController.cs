using FinanceApp.Core.Entities;
using FinanceApp.Infrastructure.Data;
using FinanceApp.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinanceApp.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TransacoesController : ControllerBase
{
    private readonly FinanceContext _context;

    public TransacoesController(FinanceContext context)
    {
        _context = context;
    }

    // GET: api/Transacoes
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TransacaoReadDTO>>> GetTransacoes()
    {

      var userId = int.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value);

      var transacoes = await _context.Transacoes
        .Where(t => t.UsuarioId == userId) // filtro por usuário logado
        .Include(t => t.Categoria)
        .Select(t => new TransacaoReadDTO
        {
            Id = t.Id,
            Valor = t.Valor,
            Data = t.Data,
            Descricao = t.Descricao,
            CategoriaNome = t.Categoria != null ? t.Categoria.Nome : string.Empty,
            UsuarioNome = t.Usuario.Nome
        })
        .ToListAsync();

    return Ok(transacoes);
    } 

    // GET: api/Transacoes/1
    [HttpGet("{id}")]
    public async Task<ActionResult<TransacaoReadDTO>> GetTransacao(int id)
    {
        var transacao = await _context.Transacoes
            .Include(t => t.Usuario)
            .Include(t => t.Categoria)
            .Where(t => t.Id == id)
            .Select(t => new TransacaoReadDTO
            {
                Id = t.Id,
                Valor = t.Valor,
                Data = t.Data,
                Descricao = t.Descricao,
                CategoriaNome = t.Categoria != null ? t.Categoria.Nome : string.Empty,
                UsuarioNome = t.Usuario != null ? t.Usuario.Nome : string.Empty
            })
            .FirstOrDefaultAsync();

        if (transacao == null)
            return NotFound();

        return Ok(transacao);
    }

    // POST: api/Transacoes
    [HttpPost]
    public async Task<ActionResult<TransacaoReadDTO>> PostTransacao(TransacaoCreateDTO dto)
    {
        var usuario = await _context.Usuarios.FindAsync(dto.UsuarioId);
        var categoria = await _context.Categorias.FindAsync(dto.CategoriaId);

        if (usuario == null || categoria == null)
            return BadRequest(new { message = "Usuário ou categoria inválidos." });

        var transacao = new Transacao
        {
            Valor = dto.Valor,
            Data = dto.Data,
            Descricao = dto.Descricao,
            UsuarioId = dto.UsuarioId,
            CategoriaId = dto.CategoriaId
        };

        _context.Transacoes.Add(transacao);
        await _context.SaveChangesAsync();

        var readDTO = new TransacaoReadDTO
        {
            Id = transacao.Id,
            Valor = transacao.Valor,
            Data = transacao.Data,
            Descricao = transacao.Descricao,
            CategoriaNome = categoria.Nome,
            UsuarioNome = usuario.Nome
        };

        return CreatedAtAction(nameof(GetTransacao), new { id = transacao.Id }, readDTO);
    }

    // PUT: api/Transacoes/1
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTransacao(int id, TransacaoCreateDTO dto)
    {
        var transacao = await _context.Transacoes.FindAsync(id);
        if (transacao == null)
            return NotFound();

        transacao.Valor = dto.Valor;
        transacao.Data = dto.Data;
        transacao.Descricao = dto.Descricao;
        transacao.CategoriaId = dto.CategoriaId;
        transacao.UsuarioId = dto.UsuarioId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Transacoes/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransacao(int id)
    {
        var transacao = await _context.Transacoes.FindAsync(id);
        if (transacao == null)
            return NotFound();

        _context.Transacoes.Remove(transacao);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}
