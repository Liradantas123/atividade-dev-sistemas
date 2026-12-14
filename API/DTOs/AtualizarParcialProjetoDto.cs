using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs
{
    public class AtualizarParcialProjetoDto
    {
        [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
        public string? Nome { get; set; }

        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
        public string? Descricao { get; set; }

        public DateTime? DataInicio { get; set; }

        public DateTime? DataFim { get; set; }

        [StringLength(30, ErrorMessage = "O status deve ter no máximo 30 caracteres.")]
        public string? Status { get; set; }
    }
}