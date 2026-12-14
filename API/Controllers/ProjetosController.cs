using ExoApi.DTOs;
using ExoApi.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace ExoApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ProjetosController : ControllerBase
    {
        private readonly ProjetoService _service;

        public ProjetosController(ProjetoService service)
        {
            _service = service;
        }

        // GET: api/projetos
        [HttpGet]
        public async Task<IActionResult> ListarTodos()
        {
            var projetos = await _service.ListarTodos();
            return Ok(projetos);
        }

        // GET: api/projetos/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> BuscarPorId(int id)
        {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var projeto = await _service.BuscarPorId(id);

            if (projeto == null)
                return NotFound("Projeto não encontrado.");

            return Ok(projeto);
        }

        // POST: api/projetos
        [HttpPost]
        public async Task<IActionResult> Criar(CriarProjetoDto dto)
        {
            var claimId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            int? usuarioId = int.TryParse(claimId, out var parsedId) ? parsedId : null;

            var projeto = await _service.Criar(dto, usuarioId);

            return CreatedAtAction(
                nameof(BuscarPorId),
                new { id = projeto.Id },
                projeto
            );
        }

        // PUT: api/projetos/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(int id, AtualizarProjetoDto dto)
        {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var projeto = await _service.Atualizar(id, dto);

            if (projeto == null)
                return NotFound("Projeto não encontrado.");

            return Ok(projeto);
        }

        // PATCH: api/projetos/1
        [HttpPatch("{id:int}")]
        public async Task<IActionResult> AtualizarParcial(int id, AtualizarParcialProjetoDto dto)
        {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var projeto = await _service.AtualizarParcial(id, dto);

            if (projeto == null)
                return NotFound("Projeto não encontrado.");

            return Ok(projeto);
        }

        // DELETE: api/projetos/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            if (id <= 0)
                return BadRequest("ID inválido.");

            var excluido = await _service.Excluir(id);

            if (!excluido)
                return NotFound("Projeto não encontrado.");

            return NoContent();
        }
    }
}