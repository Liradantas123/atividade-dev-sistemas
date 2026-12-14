using System.ComponentModel.DataAnnotations;

namespace ExoApi.DTOs
{
    public class CriarUsuarioDto
    {
        [Required(ErrorMessage = "O e-mail é obrigatório.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(150, ErrorMessage = "O e-mail deve ter no máximo 150 caracteres.")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "A senha é obrigatória.")]
        [MinLength(8, ErrorMessage = "A senha deve ter pelo menos 8 caracteres.")]
        [StringLength(150, ErrorMessage = "A senha deve ter no máximo 150 caracteres.")]
        public string Senha { get; set; } = string.Empty;
    }
}