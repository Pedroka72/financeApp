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
        var transacoes = await _context.Transacoes
            .Include(t => t.Usuario)
            .Include(t => t.Categoria)
            .Select(t => new TransacaoReadDTO
            {
                Id = t.Id,
                Valor = t.Valor,
                Data = t.Data,
                Descricao = t.Descricao,
                UsuarioNome = t.Usuario.Nome,
                CategoriaNome = t.Categoria.Nome
            })
            .ToListAsync();

        return Ok(transacoes);
    }

    // GET: api/Transacoes/5
    [HttpGet("{id}")]
    public async Task<ActionResult<TransacaoReadDTO>> GetTransacao(int id)
    {
        var transacao = await _context.Transacoes
            .Include(t => t.Usuario)
            .Include(t => t.Categoria)
            .FirstOrDefaultAsync(t => t.Id == id);

        if (transacao == null) return NotFound();

        var dto = new TransacaoReadDTO
        {
            Id = transacao.Id,
            Valor = transacao.Valor,
            Data = transacao.Data,
            Descricao = transacao.Descricao,
            UsuarioNome = transacao.Usuario.Nome,
            CategoriaNome = transacao.Categoria.Nome
        };

        return Ok(dto);
    }

    // POST: api/Transacoes
    [HttpPost]
    public async Task<ActionResult<TransacaoReadDTO>> PostTransacao(TransacaoCreateDTO dto)
    {
        var usuario = await _context.Usuarios.FindAsync(dto.UsuarioId);
        var categoria = await _context.Categorias.FindAsync(dto.CategoriaId);

        if (usuario == null || categoria == null)
            return BadRequest("Usuário ou Categoria inválidos.");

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

        var readDto = new TransacaoReadDTO
        {
            Id = transacao.Id,
            Valor = transacao.Valor,
            Data = transacao.Data,
            Descricao = transacao.Descricao,
            UsuarioNome = usuario.Nome,
            CategoriaNome = categoria.Nome
        };

        return CreatedAtAction(nameof(GetTransacao), new { id = transacao.Id }, readDto);
    }

    // PUT: api/Transacoes/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutTransacao(int id, TransacaoCreateDTO dto)
    {
        var transacao = await _context.Transacoes.FindAsync(id);
        if (transacao == null) return NotFound();

        transacao.Valor = dto.Valor;
        transacao.Data = dto.Data;
        transacao.Descricao = dto.Descricao;
        transacao.UsuarioId = dto.UsuarioId;
        transacao.CategoriaId = dto.CategoriaId;

        await _context.SaveChangesAsync();
        return NoContent();
    }

    // DELETE: api/Transacoes/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTransacao(int id)
    {
        var transacao = await _context.Transacoes.FindAsync(id);
        if (transacao == null) return NotFound();

        _context.Transacoes.Remove(transacao);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
