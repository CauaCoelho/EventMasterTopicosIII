namespace EventMaster.Web.DTOs.Certificado;

public class CertificadoValidacaoDTO
{
    public bool Valido { get; set; }

    public string CodigoValidacao { get; set; }
        = string.Empty;

    public string Titulo { get; set; }
        = string.Empty;

    public string NomeParticipante { get; set; }
        = string.Empty;

    public string NomeEvento { get; set; }
        = string.Empty;

    public DateTime DataEmissao { get; set; }

    public string Mensagem { get; set; }
        = string.Empty;
}