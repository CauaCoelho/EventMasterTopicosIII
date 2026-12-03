using System.ComponentModel.DataAnnotations;

namespace EventMaster.Web.DTOs.Certificado;

public class CertificadoCreateDTO
{
    [Range(1, int.MaxValue)]
    public int EventoId { get; set; }
}