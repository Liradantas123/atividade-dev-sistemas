namespace ExoApi.DTOs
{
    public class AtualizarProjetoDto
    {
        public string Nome { get; set; } = string.Empty;

        public string? Descricao { get; set; }

        public DateTime? DataInicio { get; set; }

        public DateTime? DataFim { get; set; }

        public string Status { get; set; } = string.Empty;
    }
}