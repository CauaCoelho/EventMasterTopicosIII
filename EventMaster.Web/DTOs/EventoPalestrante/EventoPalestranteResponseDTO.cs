namespace EventMaster.Web.DTOs.EventoPalestrante
{
    public class EventoPalestranteResponseDTO
    {
        public int Id { get; set; }

        public int EventoId { get; set; }

        public string NomeEvento { get; set; } = string.Empty;

        public int PalestranteId { get; set; }

        public string NomePalestrante { get; set; } = string.Empty;

        public string TemaApresentacao { get; set; } = string.Empty;

        public DateTime DataInicio { get; set; }

        public DateTime DataFim { get; set; }
    }
}
