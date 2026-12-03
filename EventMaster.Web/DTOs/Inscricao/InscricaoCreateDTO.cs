using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.Inscricao;

public class InscricaoCreateDTO
{
    [Range(1, int.MaxValue)]
    public int EventoId { get; set; }

    [Range(1, int.MaxValue)]
    public int LoteIngressoId { get; set; }
}