using System.Text.RegularExpressions;
using EventMaster.Data.Context;
using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.Certificado;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class CertificadosController : ControllerBase
{
    private readonly EventMasterDbContext _context;
    private readonly CertificadoService _certificadoService;
    private readonly UsuarioAtualService _usuarioAtual;

    public CertificadosController(
        EventMasterDbContext context,
        CertificadoService certificadoService,
        UsuarioAtualService usuarioAtual)
    {
        _context = context;
        _certificadoService = certificadoService;
        _usuarioAtual = usuarioAtual;
    }

    // POST: api/Certificados
    [HttpPost]
    [Authorize(Roles = "Participante")]
    public async Task<IActionResult> Emitir(
        CertificadoCreateDTO dto)
    {
        var usuario = await _usuarioAtual.ObterAsync();

        if (usuario == null ||
            usuario.Perfil != PerfilUsuario.Participante ||
            !usuario.ParticipanteId.HasValue)
        {
            return Forbid();
        }

        try
        {
            var certificado =
                await _certificadoService.EmitirAsync(
                    usuario.ParticipanteId.Value,
                    dto.EventoId);

            return CreatedAtAction(
                nameof(ObterMeu),
                new { id = certificado.Id },
                certificado);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new
            {
                mensagem = ex.Message
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new
            {
                mensagem = ex.Message
            });
        }
    }

    // GET: api/Certificados/meus
    [HttpGet("meus")]
    [Authorize(Roles = "Participante")]
    public async Task<IActionResult> ListarMeus()
    {
        var usuario = await _usuarioAtual.ObterAsync();

        if (usuario == null ||
            usuario.Perfil != PerfilUsuario.Participante ||
            !usuario.ParticipanteId.HasValue)
        {
            return Forbid();
        }

        var certificados =
            await _certificadoService.ListarMeusAsync(
                usuario.ParticipanteId.Value);

        return Ok(certificados);
    }

    // GET: api/Certificados/1
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Participante")]
    public async Task<IActionResult> ObterMeu(int id)
    {
        var usuario = await _usuarioAtual.ObterAsync();

        if (usuario == null ||
            usuario.Perfil != PerfilUsuario.Participante ||
            !usuario.ParticipanteId.HasValue)
        {
            return Forbid();
        }

        var certificado =
            await _certificadoService.ObterMeuAsync(
                id,
                usuario.ParticipanteId.Value);

        if (certificado == null)
        {
            return NotFound(new
            {
                mensagem = "Certificado não encontrado."
            });
        }

        return Ok(certificado);
    }

    // GET: api/Certificados/validar/CODIGO
    [HttpGet("validar/{codigo}")]
    [AllowAnonymous]
    public async Task<IActionResult> Validar(string codigo)
    {
        if (string.IsNullOrWhiteSpace(codigo) ||
            !Regex.IsMatch(
                codigo.Trim(),
                "^[a-fA-F0-9]{48}$"))
        {
            return BadRequest(new
            {
                valido = false,
                mensagem =
                    "Código de validação inválido."
            });
        }

        var certificado =
            await _certificadoService.ValidarAsync(codigo);

        if (certificado == null)
        {
            return NotFound(new
            {
                valido = false,
                mensagem =
                    "Certificado não encontrado."
            });
        }

        return Ok(certificado);
    }

    // GET: api/Certificados/evento/1
    [HttpGet("evento/{eventoId:int}")]
    [Authorize(Roles = "Administrador,Organizador")]
    public async Task<IActionResult> ListarPorEvento(
        int eventoId)
    {
        var eventoExiste = await _context.Eventos
            .AnyAsync(e => e.Id == eventoId);

        if (!eventoExiste)
        {
            return NotFound(new
            {
                mensagem = "Evento não encontrado."
            });
        }

        if (!await _usuarioAtual
            .PodeGerenciarEventoAsync(eventoId))
        {
            return Forbid();
        }

        var certificados =
            await _certificadoService.ListarPorEventoAsync(
                eventoId);

        return Ok(certificados);
    }
}