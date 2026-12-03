using System.Text.Json;
using System.Text.Json.Serialization;

namespace EventMaster.Web.DTOs.Cep;

public class ViaCepResponseDTO
{
    [JsonPropertyName("cep")]
    public string? Cep { get; set; }

    [JsonPropertyName("logradouro")]
    public string? Logradouro { get; set; }

    [JsonPropertyName("complemento")]
    public string? Complemento { get; set; }

    [JsonPropertyName("bairro")]
    public string? Bairro { get; set; }

    [JsonPropertyName("localidade")]
    public string? Localidade { get; set; }

    [JsonPropertyName("uf")]
    public string? Uf { get; set; }

    [JsonPropertyName("ibge")]
    public string? Ibge { get; set; }

    [JsonPropertyName("ddd")]
    public string? Ddd { get; set; }

    [JsonPropertyName("erro")]
    public JsonElement Erro { get; set; }

    [JsonIgnore]
    public bool CepNaoEncontrado =>
        Erro.ValueKind == JsonValueKind.True ||
        (Erro.ValueKind == JsonValueKind.String &&
         string.Equals(
             Erro.GetString(),
             "true",
             StringComparison.OrdinalIgnoreCase));
}