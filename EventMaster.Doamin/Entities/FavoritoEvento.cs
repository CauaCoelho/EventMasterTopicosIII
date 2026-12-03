namespace EventMaster.Domain.Entities;

public class FavoritoEvento
{
    private FavoritoEvento() { }

    public int Id { get; private set; }

    public int ParticipanteId { get; private set; }
    public Participante Participante { get; private set; } = null!;

    public int EventoId { get; private set; }
    public Evento Evento { get; private set; } = null!;

    public DateTime DataAdicao { get; private set; }

    public static FavoritoEvento Criar(
        int participanteId,
        int eventoId)
    {
        if (participanteId <= 0 || eventoId <= 0)
            throw new ArgumentException(
                "Participante ou evento inválido.");

        return new FavoritoEvento
        {
            ParticipanteId = participanteId,
            EventoId = eventoId,
            DataAdicao = DateTime.UtcNow
        };
    }
}