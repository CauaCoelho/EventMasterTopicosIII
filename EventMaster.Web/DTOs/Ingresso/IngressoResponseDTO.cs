using EventMaster.Domain.Enums;

namespace EventMaster.Web.DTOs.Ingresso;

public class IngressoResponseDTO
{
    public int Id { get; set; }

    public string Codigo { get; set; }
        = string.Empty;

    public DateTime DataEmissao { get; set; }

    public StatusIngresso Status { get; set; }

    public int InscricaoId { get; set; }

    public int EventoId { get; set; }

    public string NomeEvento { get; set; }
        = string.Empty;

    public DateTime DataInicioEvento { get; set; }

    public DateTime DataFimEvento { get; set; }

    public string NomeParticipante { get; set; }
        = string.Empty;

    public string NomeLote { get; set; }
        = string.Empty;

    public bool CheckInRealizado { get; set; }
}