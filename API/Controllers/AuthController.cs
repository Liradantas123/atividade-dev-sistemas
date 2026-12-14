using ExoApi.Data;
using ExoApi.Models;
using ExoApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

namespace ExoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly JwtService _jwtService;

        public AuthController(AppDbContext context, JwtService jwtService)
        {
            _context = context;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Registrar(UsuarioRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) ||
                string.IsNullOrWhiteSpace(request.Senha) ||
                request.Senha.Length < 8)
            {
                return BadRequest("Informe email e senha com pelo menos 8 caracteres.");
            }

            var email = request.Email.Trim().ToLowerInvariant();

            if (await _context.Usuarios.AnyAsync(u => u.Email == email))
                return Conflict("Email já cadastrado.");

            var salt = RandomNumberGenerator.GetBytes(16);

            var hash = Rfc2898DeriveBytes.Pbkdf2(
                request.Senha,
                salt,
                100000,
                HashAlgorithmName.SHA256,
                32
            );

            var senhaProtegida =
                Convert.ToBase64String(salt) + "." +
                Convert.ToBase64String(hash);

            var usuario = new Usuario
            {
                Email = email,
                Senha = senhaProtegida
            };

            _context.Usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return Created("", new { usuario.Id, usuario.Email });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(UsuarioRequest request)
        {
            var email = request.Email?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(request.Senha))
                return BadRequest("Informe email e senha.");

            var usuario = await _context.Usuarios
                .FirstOrDefaultAsync(u => u.Email == email);

            if (usuario == null)
                return Unauthorized("Email ou senha inválidos.");

            var partes = usuario.Senha.Split('.');

            if (partes.Length != 2)
                return Unauthorized("Email ou senha inválidos.");

            try
            {
                var salt = Convert.FromBase64String(partes[0]);
                var hashArmazenado = Convert.FromBase64String(partes[1]);

                var hashInformado = Rfc2898DeriveBytes.Pbkdf2(
                    request.Senha,
                    salt,
                    100000,
                    HashAlgorithmName.SHA256,
                    32
                );

                if (!CryptographicOperations.FixedTimeEquals(
                    hashArmazenado, hashInformado))
                    return Unauthorized("Email ou senha inválidos.");

                var token = _jwtService.GerarToken(usuario.Id, usuario.Email);

                return Ok(new { token });
            }
            catch (FormatException)
            {
                return Unauthorized("Email ou senha inválidos.");
            }
        }
    }

    public class UsuarioRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Senha { get; set; } = string.Empty;
    }
}