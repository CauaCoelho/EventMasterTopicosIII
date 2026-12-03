namespace EventMaster.Web.DTOs.CheckIn;

public class CheckInResponseDTO
{
    public int Id { get; set; }

    public int IngressoId { get; set; }

    public int InscricaoId { get; set; }

    public int EventoId { get; set; }

    public string NomeEvento { get; set; }
        = string.Empty;

    public int ParticipanteId { get; set; }

    public string NomeParticipante { get; set; }
        = string.Empty;

    public DateTime DataHoraEntrada { get; set; }

    public string? Responsavel { get; set; }

    public string Mensagem { get; set; }
        = string.Empty;
}