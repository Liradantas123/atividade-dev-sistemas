using ExoApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TesteController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TesteController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("banco")]
        public async Task<IActionResult> TestarBanco()
        {
            bool conectado = await _context.Database.CanConnectAsync();

            if (conectado)
                return Ok("Conexão com o banco ExoApi realizada!");

            return StatusCode(500, "Não foi possível conectar ao banco.");
        }
    }
}