using EventMaster.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace EventMaster.Domain.Entities;

public class Inscricao
{
    private Inscricao() { }

    public int Id { get; private set; }

    public DateTime DataInscricao { get; private set; }

    public StatusInscricao Status { get; private set; }

    public int ParticipanteId { get; private set; }

    public Participante Participante { get; private set; } = null!;

    public int EventoId { get; private set; }

    public Evento Evento { get; private set; } = null!;

    public int LoteIngressoId { get; private set; }

    public LoteIngresso LoteIngresso { get; private set; } = null!;

    public Ingresso? Ingresso { get; private set; }

    public ICollection<Pagamento> Pagamentos { get; private set; }
        = new List<Pagamento>();

    public static Inscricao Criar(
        int participanteId,
        int eventoId,
        int loteIngressoId)
    {
        if (participanteId <= 0 ||
            eventoId <= 0 ||
            loteIngressoId <= 0)
            throw new ArgumentException(
                "Informe participante, evento e lote válidos.");

        return new Inscricao
        {
            ParticipanteId = participanteId,
            EventoId = eventoId,
            LoteIngressoId = loteIngressoId,
            DataInscricao = DateTime.UtcNow,
            Status = StatusInscricao.Confirmada
        };
    }

    public void Cancelar()
    {
        if (Status == StatusInscricao.Cancelada)
            throw new InvalidOperationException(
                "Esta inscrição já foi cancelada.");

        Status = StatusInscricao.Cancelada;
    }
}