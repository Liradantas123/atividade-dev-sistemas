namespace ExoApi.DTOs
{
    public class CriarProjetoDto
    {
        public string Nome { get; set; } = string.Empty;

        public string? Descricao { get; set; }

        public DateTime? DataInicio { get; set; }

        public DateTime? DataFim { get; set; }
    }
}