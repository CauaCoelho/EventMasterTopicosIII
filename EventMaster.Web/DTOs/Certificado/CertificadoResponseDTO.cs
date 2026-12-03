namespace EventMaster.Web.DTOs.Certificado;

public class CertificadoResponseDTO
{
    public int Id { get; set; }

    public string CodigoValidacao { get; set; }
        = string.Empty;

    public string Titulo { get; set; }
        = string.Empty;

    public DateTime DataEmissao { get; set; }

    public int CheckInId { get; set; }

    public DateTime DataHoraEntrada { get; set; }

    public int ParticipanteId { get; set; }

    public string NomeParticipante { get; set; }
        = string.Empty;

    public int EventoId { get; set; }

    public string NomeEvento { get; set; }
        = string.Empty;

    public DateTime DataInicioEvento { get; set; }

    public DateTime DataFimEvento { get; set; }
}