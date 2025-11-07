using FinanceApp.Core.Entities;
using FinanceApp.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace FinanceApp.API.Controllers
{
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

        //REGISTRO NORMAL (USER)
        [HttpPost("registro")]
        public async Task<IActionResult> Register(RegistroDTO dto)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { message = "Email já cadastrado" });

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Role = "User" // Define o papel padrão como "User"
            };

            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUsuarioPorId), new { id = usuario.Id }, new { usuario.Id, usuario.Nome, usuario.Email, usuario.Role });
        }

        // REGISTRO ADMIN
        [Authorize(Roles = "Admin")]
        [HttpPost("registro-admin")]
        public async Task<IActionResult> RegisterAdmin(RegistroDTO dto)
        {
            if (await _context.Usuarios.AnyAsync(u => u.Email == dto.Email))
                return BadRequest(new { message = "Email já cadastrado" });

            var usuario = new Usuario
            {
                Nome = dto.Nome,
                Email = dto.Email,
                Role = "Admin"
            };

            usuario.SenhaHash = _passwordHasher.HashPassword(usuario, dto.Senha);

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Administrador criado com sucesso!" });
        }

        //LOGIN
        [HttpPost("login")]
        public async Task<ActionResult<AutenticacaoDTO>> Login(LoginDTO dto)
        {
            var usuario = await _context.Usuarios.SingleOrDefaultAsync(u => u.Email == dto.Email);
            if (usuario == null)
                return Unauthorized(new { message = "Credenciais inválidas" });

            var verify = _passwordHasher.VerifyHashedPassword(usuario, usuario.SenhaHash, dto.Senha);
            if (verify == PasswordVerificationResult.Failed)
                return Unauthorized(new { message = "Credenciais inválidas" });

            var token = _tokenService.GenerateToken(usuario);

            return Ok(new AutenticacaoDTO
            {
                Token = token,
                ExpiresAt = _tokenService.GetExpiry(),
                Role = usuario.Role,
                Nome = usuario.Nome
            });
        }

        // PEGA DADOS DO USUÁRIO LOGADO
        [Authorize]
        [HttpGet("me")]
        public IActionResult GetCurrentUser()

        {
           var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
           var email = User.FindFirst(ClaimTypes.Email)?.Value;
           var nome = User.FindFirst("nome")?.Value;
           var role = User.FindFirst(ClaimTypes.Role)?.Value;

            return Ok(new
            {
                Id = userId,
                Nome = nome,
                Email = email,
                Role = role
            });
       
        }


        // CONSULTA DE USUÁRIO ESPECÍFICO (só admins)
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUsuarioPorId(int id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null) return NotFound();

            return Ok(usuario);
        }
    }
}
