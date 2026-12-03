using EventMaster.Data.Context;
using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.Inscricao;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public class InscricoesController : ControllerBase
{
    private readonly EventMasterDbContext _context;
    private readonly InscricaoService _inscricaoService;
    private readonly UsuarioAtualService _usuarioAtual;

    public InscricoesController(
        EventMasterDbContext context,
        InscricaoService inscricaoService,
        UsuarioAtualService usuarioAtual)
    {
        _context = context;
        _inscricaoService = inscricaoService;
        _usuarioAtual = usuarioAtual;
    }

    // POST: api/Inscricoes
    [Authorize(Roles = "Participante")]
    [HttpPost]
    public async Task<IActionResult> Criar(
        InscricaoCreateDTO dto)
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
            var inscricao =
                await _inscricaoService.RealizarAsync(
                    usuario.ParticipanteId.Value,
                    dto);

            return CreatedAtAction(
                nameof(ObterMinha),
                new { id = inscricao.Id },
                inscricao);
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

    // GET: api/Inscricoes/minhas
    [Authorize(Roles = "Participante")]
    [HttpGet("minhas")]
    public async Task<IActionResult> ListarMinhas()
    {
        var usuario = await _usuarioAtual.ObterAsync();

        if (usuario == null ||
            usuario.Perfil != PerfilUsuario.Participante ||
            !usuario.ParticipanteId.HasValue)
        {
            return Forbid();
        }

        var inscricoes =
            await _inscricaoService.ListarMinhasAsync(
                usuario.ParticipanteId.Value);

        return Ok(inscricoes);
    }

    // GET: api/Inscricoes/1
    [Authorize(Roles = "Participante")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterMinha(int id)
    {
        var usuario = await _usuarioAtual.ObterAsync();

        if (usuario == null ||
            usuario.Perfil != PerfilUsuario.Participante ||
            !usuario.ParticipanteId.HasValue)
        {
            return Forbid();
        }

        var inscricao =
            await _inscricaoService.ObterMinhaAsync(
                id,
                usuario.ParticipanteId.Value);

        if (inscricao == null)
            return NotFound(new
            {
                mensagem = "Inscrição não encontrada."
            });

        return Ok(inscricao);
    }

    // GET: api/Inscricoes/evento/1
    [Authorize(Roles = "Administrador,Organizador")]
    [HttpGet("evento/{eventoId:int}")]
    public async Task<IActionResult> ListarPorEvento(
        int eventoId)
    {
        var eventoExiste = await _context.Eventos
            .AnyAsync(e => e.Id == eventoId);

        if (!eventoExiste)
            return NotFound(new
            {
                mensagem = "Evento não encontrado."
            });

        if (!await _usuarioAtual.PodeGerenciarEventoAsync(
            eventoId))
        {
            return Forbid();
        }

        var inscricoes =
            await _inscricaoService.ListarPorEventoAsync(
                eventoId);

        return Ok(inscricoes);
    }
}