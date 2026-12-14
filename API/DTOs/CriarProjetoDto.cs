using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs
{
    public class CriarProjetoDto
    {
        [Required(ErrorMessage = "O nome do projeto é obrigatório.")]
        [StringLength(150, ErrorMessage = "O nome deve ter no máximo 150 caracteres.")]
        public string Nome { get; set; } = string.Empty;

        [StringLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres.")]
        public string? Descricao { get; set; }

        public DateTime? DataInicio { get; set; }

        public DateTime? DataFim { get; set; }
    }
}