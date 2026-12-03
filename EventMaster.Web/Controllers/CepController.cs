using EventMaster.Web.DTOs.Cep;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EventMaster.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador")]
public class CepController : ControllerBase
{
    private readonly CepService _cepService;

    public CepController(CepService cepService)
    {
        _cepService = cepService;
    }

    // GET: api/Cep/01001000
    [HttpGet("{cep}")]
    [ProducesResponseType(
        typeof(CepResponseDTO),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
        StatusCodes.Status403Forbidden)]
    [ProducesResponseType(
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        StatusCodes.Status503ServiceUnavailable)]
    [ProducesResponseType(
        StatusCodes.Status504GatewayTimeout)]
    public async Task<IActionResult> Consultar(
        string cep,
        CancellationToken cancellationToken)
    {
        try
        {
            var endereco =
                await _cepService.ConsultarAsync(
                    cep,
                    cancellationToken);

            return Ok(endereco);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }
        catch (TimeoutException)
        {
            return StatusCode(
                StatusCodes.Status504GatewayTimeout,
                new
                {
                    mensagem =
                        "O serviço de consulta de CEP " +
                        "demorou demais para responder. " +
                        "Tente novamente."
                });
        }
        catch (HttpRequestException)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new
                {
                    mensagem =
                        "O serviço de consulta de CEP " +
                        "está temporariamente indisponível. " +
                        "Preencha o endereço manualmente " +
                        "ou tente novamente."
                });
        }
    }
}