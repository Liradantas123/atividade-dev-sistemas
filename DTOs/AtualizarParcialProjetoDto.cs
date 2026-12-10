namespace ExoApi.DTOs
{
    public class AtualizarParcialProjetoDto
    {
        public string? Nome { get; set; }

        public string? Descricao { get; set; }

        public DateTime? DataInicio { get; set; }

        public DateTime? DataFim { get; set; }

        public string? Status { get; set; }
    }
}