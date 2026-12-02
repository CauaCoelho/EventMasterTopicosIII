using EventMaster.Domain.Enums;

namespace EventMaster.Web.DTOs.Evento
{
    public class EventoResponseDTO
    {
        public int Id { get; set; }

        public string Nome { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public DateTime DataInicio { get; set; }

        public DateTime DataFim { get; set; }

        public int Capacidade { get; set; }

        public int OrganizadorId { get; set; }

        public int LocalEventoId { get; set; }

        public int CategoriaEventoId { get; set; }

        public StatusEvento Status { get; set; }
    }
}
