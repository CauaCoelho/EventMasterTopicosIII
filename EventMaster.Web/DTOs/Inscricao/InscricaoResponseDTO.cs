using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.Ingresso;

namespace EventMaster.Web.DTOs.Inscricao;

public class InscricaoResponseDTO
{
    public int Id { get; set; }

    public DateTime DataInscricao { get; set; }

    public StatusInscricao Status { get; set; }

    public int ParticipanteId { get; set; }

    public string NomeParticipante { get; set; }
        = string.Empty;

    public int EventoId { get; set; }

    public string NomeEvento { get; set; }
        = string.Empty;

    public int LoteIngressoId { get; set; }

    public string NomeLote { get; set; }
        = string.Empty;

    public decimal Preco { get; set; }

    public IngressoResponseDTO? Ingresso { get; set; }
}