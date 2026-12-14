using ExoApi.Data;
using ExoApi.DTOs;
using ExoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace ExoApi.Services
{
    public class ProjetoService
    {
        private readonly AppDbContext _context;

        public ProjetoService(AppDbContext context)
        {
            _context = context;
        }

        // GET - Listar todos os projetos
        public async Task<List<Projeto>> ListarTodos()
        {
            return await _context.Projetos.ToListAsync();
        }

        // GET - Buscar projeto pelo ID
        public async Task<Projeto?> BuscarPorId(int id)
        {
            return await _context.Projetos.FindAsync(id);
        }

        // POST - Criar projeto
        public async Task<Projeto> Criar(CriarProjetoDto dto, int? usuarioId = null)
        {
            var projeto = new Projeto
            {
                Nome = dto.Nome,
                Descricao = dto.Descricao,
                DataInicio = dto.DataInicio,
                DataFim = dto.DataFim,
                Status = "Pendente",
                UsuarioId = usuarioId
            };

            _context.Projetos.Add(projeto);
            await _context.SaveChangesAsync();

            return projeto;
        }

        // PUT - Atualizar projeto completo
        public async Task<Projeto?> Atualizar(int id, AtualizarProjetoDto dto)
        {
            var projeto = await _context.Projetos.FindAsync(id);

            if (projeto == null)
                return null;

            projeto.Nome = dto.Nome;
            projeto.Descricao = dto.Descricao;
            projeto.DataInicio = dto.DataInicio;
            projeto.DataFim = dto.DataFim;
            projeto.Status = string.IsNullOrWhiteSpace(dto.Status) ? projeto.Status : dto.Status;

            await _context.SaveChangesAsync();

            return projeto;
        }

        // PATCH - Atualizar projeto parcialmente
        public async Task<Projeto?> AtualizarParcial(int id, AtualizarParcialProjetoDto dto)
        {
            var projeto = await _context.Projetos.FindAsync(id);

            if (projeto == null)
                return null;

            if (!string.IsNullOrWhiteSpace(dto.Nome))
                projeto.Nome = dto.Nome;

            if (dto.Descricao != null)
                projeto.Descricao = dto.Descricao;

            if (dto.DataInicio.HasValue)
                projeto.DataInicio = dto.DataInicio;

            if (dto.DataFim.HasValue)
                projeto.DataFim = dto.DataFim;

            if (!string.IsNullOrWhiteSpace(dto.Status))
                projeto.Status = dto.Status;

            await _context.SaveChangesAsync();

            return projeto;
        }

        // DELETE - Excluir projeto
        public async Task<bool> Excluir(int id)
        {
            var projeto = await _context.Projetos.FindAsync(id);

            if (projeto == null)
                return false;

            _context.Projetos.Remove(projeto);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}