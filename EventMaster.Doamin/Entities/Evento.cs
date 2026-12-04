using System.ComponentModel.DataAnnotations;
using EventMaster.Domain.Enums;

namespace EventMaster.Domain.Entities
{
    public class Evento
    {
        private Evento() { }

        public int Id { get; private set; }

        [Required(ErrorMessage = "O nome do evento é obrigatório.")]
        [StringLength(120, MinimumLength = 3)]
        public string Nome { get; private set; } = string.Empty;

        [StringLength(2000)]
        public string Descricao { get; private set; } = string.Empty;

        [Required]
        public DateTime DataInicio { get; private set; }

        [Required]
        public DateTime DataFim { get; private set; }

        [Range(1, 100000)]
        public int Capacidade { get; private set; }

        public StatusEvento Status { get; private set; }

        public int OrganizadorId { get; private set; }
        public int LocalEventoId { get; private set; }
        public int CategoriaEventoId { get; private set; }

        public Organizador Organizador { get; private set; } = null!;
        public LocalEvento LocalEvento { get; private set; } = null!;
        public CategoriaEvento CategoriaEvento { get; private set; } = null!;

        public ICollection<EventoPalestrante> EventoPalestrante
        { get; private set; } = new List<EventoPalestrante>();

        public static Evento Criar(
            string nome,
            string descricao,
            DateTime dataInicio,
            DateTime dataFim,
            int capacidade,
            int organizadorId,
            int localEventoId,
            int categoriaEventoId)
        {
            Validar(
                nome,
                dataInicio,
                dataFim,
                capacidade,
                organizadorId,
                localEventoId,
                categoriaEventoId);

            return new Evento
            {
                Nome = nome.Trim(),
                Descricao = descricao?.Trim() ?? string.Empty,
                DataInicio = dataInicio,
                DataFim = dataFim,
                Capacidade = capacidade,
                OrganizadorId = organizadorId,
                LocalEventoId = localEventoId,
                CategoriaEventoId = categoriaEventoId,
                Status = StatusEvento.Rascunho
            };
        }

        public void Atualizar(
            string nome,
            string descricao,
            DateTime dataInicio,
            DateTime dataFim,
            int capacidade,
            int organizadorId,
            int localEventoId,
            int categoriaEventoId)
        {
            if (Status != StatusEvento.Rascunho)
            {
                throw new InvalidOperationException(
                    "Somente eventos em rascunho podem ser editados.");
            }

            Validar(
                nome,
                dataInicio,
                dataFim,
                capacidade,
                organizadorId,
                localEventoId,
                categoriaEventoId);

            Nome = nome.Trim();
            Descricao = descricao?.Trim() ?? string.Empty;
            DataInicio = dataInicio;
            DataFim = dataFim;
            Capacidade = capacidade;
            OrganizadorId = organizadorId;
            LocalEventoId = localEventoId;
            CategoriaEventoId = categoriaEventoId;
        }

        public void Publicar()
        {
            if (Status != StatusEvento.Rascunho)
            {
                throw new InvalidOperationException(
                    "Somente eventos em rascunho podem ser publicados.");
            }

            if (DataInicio <= DateTime.Now)
            {
                throw new InvalidOperationException(
                    "Não é possível publicar um evento cuja data de início já passou.");
            }

            Status = StatusEvento.Publicado;
        }

        public void Cancelar()
        {
            if (Status != StatusEvento.Publicado || DataInicio <= DateTime.Now)
                throw new InvalidOperationException("Somente eventos publicados que ainda não começaram podem ser cancelados.");
            Status = StatusEvento.Cancelado;
        }

        public void Encerrar()
        {
            if (Status != StatusEvento.Publicado || DataFim > DateTime.Now)
                throw new InvalidOperationException("Somente eventos publicados cujo período terminou podem ser encerrados.");
            Status = StatusEvento.Encerrado;
        }

        private static void Validar(
            string nome,
            DateTime dataInicio,
            DateTime dataFim,
            int capacidade,
            int organizadorId,
            int localEventoId,
            int categoriaEventoId)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException(
                    "O nome do evento é obrigatório.", nameof(nome));

            if (nome.Trim().Length < 3 || nome.Trim().Length > 120)
                throw new ArgumentException(
                    "O nome do evento deve ter entre 3 e 120 caracteres.",
                    nameof(nome));

            if (dataInicio >= dataFim)
                throw new ArgumentException(
                    "A data de início deve ser anterior à data de fim.",
                    nameof(dataInicio));

            if (capacidade < 1 || capacidade > 100000)
                throw new ArgumentOutOfRangeException(
                    nameof(capacidade),
                    "A capacidade deve estar entre 1 e 100.000.");

            if (organizadorId <= 0)
                throw new ArgumentException(
                    "Selecione um organizador válido.", nameof(organizadorId));

            if (localEventoId <= 0)
                throw new ArgumentException(
                    "Selecione um local válido.", nameof(localEventoId));

            if (categoriaEventoId <= 0)
                throw new ArgumentException(
                    "Selecione uma categoria válida.", nameof(categoriaEventoId));
        }
    }
}