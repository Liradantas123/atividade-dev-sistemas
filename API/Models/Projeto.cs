namespace ExoApi.Models
{
    public class Projeto
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string? Descricao { get; set; }

        public DateTime? DataInicio { get; set; }

        public DateTime? DataFim { get; set; }

        public string Status { get; set; } = "Pendente";

        public int? UsuarioId { get; set; }
    }
}