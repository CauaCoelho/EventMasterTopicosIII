namespace EventMaster.Web.DTOs.Cep;

public class CepResponseDTO
{
    public string Cep { get; set; }
        = string.Empty;

    public string Logradouro { get; set; }
        = string.Empty;

    public string Complemento { get; set; }
        = string.Empty;

    public string Bairro { get; set; }
        = string.Empty;

    public string Cidade { get; set; }
        = string.Empty;

    public string Estado { get; set; }
        = string.Empty;

    public string Ibge { get; set; }
        = string.Empty;

    public string Ddd { get; set; }
        = string.Empty;

    public string Fonte { get; set; }
        = "ViaCEP";
}