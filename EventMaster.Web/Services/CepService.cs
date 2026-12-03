using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.RegularExpressions;
using EventMaster.Web.DTOs.Cep;

namespace EventMaster.Web.Services;

public class CepService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<CepService> _logger;

    public CepService(
        HttpClient httpClient,
        ILogger<CepService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<CepResponseDTO> ConsultarAsync(
        string cep,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(cep))
        {
            throw new ArgumentException(
                "Informe um CEP.");
        }

        cep = cep.Trim();

        if (!Regex.IsMatch(
            cep,
            @"\A[0-9]{5}-?[0-9]{3}\z"))
        {
            throw new ArgumentException(
                "CEP inválido. Informe 8 dígitos.");
        }

        // Remove o hífen antes da consulta.
        cep = cep.Replace("-", string.Empty);

        try
        {
            using var resposta =
                await _httpClient.GetAsync(
                    $"ws/{cep}/json/",
                    cancellationToken);

            if (resposta.StatusCode ==
                HttpStatusCode.NotFound)
            {
                throw new KeyNotFoundException(
                    "CEP não encontrado.");
            }

            if (!resposta.IsSuccessStatusCode)
            {
                _logger.LogWarning(
                    "ViaCEP retornou HTTP {StatusCode}.",
                    (int)resposta.StatusCode);

                throw new HttpRequestException(
                    "O serviço ViaCEP está indisponível.");
            }

            var dados = await resposta.Content
                .ReadFromJsonAsync<ViaCepResponseDTO>(
                    cancellationToken: cancellationToken);

            if (dados == null)
            {
                throw new HttpRequestException(
                    "O ViaCEP retornou uma resposta vazia.");
            }

            if (dados.CepNaoEncontrado)
            {
                throw new KeyNotFoundException(
                    "CEP não encontrado.");
            }

            if (string.IsNullOrWhiteSpace(dados.Cep) ||
                string.IsNullOrWhiteSpace(dados.Localidade) ||
                string.IsNullOrWhiteSpace(dados.Uf))
            {
                throw new HttpRequestException(
                    "O ViaCEP retornou dados inválidos.");
            }

            return new CepResponseDTO
            {
                Cep = dados.Cep,

                Logradouro =
                    dados.Logradouro ?? string.Empty,

                Complemento =
                    dados.Complemento ?? string.Empty,

                Bairro =
                    dados.Bairro ?? string.Empty,

                Cidade = dados.Localidade,

                Estado = dados.Uf,

                Ibge =
                    dados.Ibge ?? string.Empty,

                Ddd =
                    dados.Ddd ?? string.Empty,

                Fonte = "ViaCEP"
            };
        }
        catch (OperationCanceledException ex)
            when (!cancellationToken.IsCancellationRequested)
        {
            _logger.LogWarning(
                ex,
                "Tempo limite excedido na consulta ao ViaCEP.");

            throw new TimeoutException(
                "O ViaCEP demorou demais para responder.",
                ex);
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(
                ex,
                "Falha na comunicação com o ViaCEP.");

            throw;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(
                ex,
                "Resposta inválida recebida do ViaCEP.");

            throw new HttpRequestException(
                "Não foi possível interpretar a resposta do ViaCEP.",
                ex);
        }
    }
}