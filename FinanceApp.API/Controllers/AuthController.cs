using FinanceApp.Core.Entities;
using FinanceApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly FinanceContext _context;
    private readonly IPasswordHasher<Usuario> _passwordHasher;
    private readonly ITokenService _tokenService;

    public AuthController(FinanceContext context, IPasswordHasher<Usuario> passwordHasher, ITokenService tokenService)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Register(RegistroDTO dto)
    {
        if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
            return BadRequest(new { message = "Email já cadastrado" });

        var usuario = new Usuario
        {
            Nome = dto.Nome,
            Email = dto.Email,
        };

        usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);

        _context.Usuarios.Add(usuario);
        await _context.SaveChangesAsync();

        return CreatedAtAction(null, new { id = usuario.Id });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AutenticaçãoDTO>> Login(LoginDTO dto)
    {
        var usuario = await _context.Usuarios.SingleOrDefaultAsync(u => u.Email == dto.Email);
        if (usuario == null) return Unauthorized(new { message = "Credenciais inválidas" });

        var verify = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, dto.Senha);
        if (verify == PasswordVerificationResult.Failed) return Unauthorized(new { message = "Credenciais inválidas" });

        var token = _tokenService.GenerateToken(usuario);

        return Ok(new AutenticaçãoDTO { Token = token, ExpiresAt = _tokenService.GetExpiry() });
    }
}