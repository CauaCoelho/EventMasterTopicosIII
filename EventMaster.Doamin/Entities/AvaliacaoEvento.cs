using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

public class AvaliacaoEvento
{
    private AvaliacaoEvento() { }

    public int Id { get; private set; }

    public int ParticipanteId { get; private set; }
    public Participante Participante { get; private set; } = null!;

    public int EventoId { get; private set; }
    public Evento Evento { get; private set; } = null!;

    public int Nota { get; private set; }

    [StringLength(1000)]
    public string Comentario { get; private set; } = string.Empty;

    public DateTime DataAvaliacao { get; private set; }

    public static AvaliacaoEvento Criar(
        int participanteId,
        int eventoId,
        int nota,
        string? comentario)
    {
        if (participanteId <= 0 || eventoId <= 0)
            throw new ArgumentException("Participante ou evento inválido.");

        if (nota < 1 || nota > 5)
            throw new ArgumentException("A nota deve estar entre 1 e 5.");

        if (comentario?.Length > 1000)
            throw new ArgumentException(
                "O comentário não pode ultrapassar 1000 caracteres.");

        return new AvaliacaoEvento
        {
            ParticipanteId = participanteId,
            EventoId = eventoId,
            Nota = nota,
            Comentario = comentario?.Trim() ?? string.Empty,
            DataAvaliacao = DateTime.UtcNow
        };
    }
}