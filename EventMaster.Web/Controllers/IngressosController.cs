using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QRCoder;

namespace EventMaster.Web.Controllers;

[ApiController]
[Authorize(Roles = "Participante")]
[Route("api/[controller]")]
public class IngressosController : ControllerBase
{
    private readonly EventMasterDbContext _context;
    private readonly UsuarioAtualService _usuarioAtual;

    public IngressosController(
        EventMasterDbContext context,
        UsuarioAtualService usuarioAtual)
    {
        _context = context;
        _usuarioAtual = usuarioAtual;
    }

    // GET: api/Ingressos/meus
    [HttpGet("meus")]
    public async Task<IActionResult> ListarMeus()
    {
        var usuario = await _usuarioAtual.ObterAsync();

        if (usuario == null ||
            usuario.Perfil != PerfilUsuario.Participante ||
            !usuario.ParticipanteId.HasValue)
        {
            return Forbid();
        }

        var participanteId =
            usuario.ParticipanteId.Value;

        var ingressos = await ConsultaCompleta()
            .AsNoTracking()
            .Where(i =>
                i.Inscricao.ParticipanteId == participanteId)
            .OrderByDescending(i => i.DataEmissao)
            .ToListAsync();

        return Ok(ingressos.Select(
            i => InscricaoService.MapearIngresso(i)));
    }

    // GET: api/Ingressos/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var usuario = await _usuarioAtual.ObterAsync();

        if (usuario == null ||
            usuario.Perfil != PerfilUsuario.Participante ||
            !usuario.ParticipanteId.HasValue)
        {
            return Forbid();
        }

        var participanteId =
            usuario.ParticipanteId.Value;

        var ingresso = await ConsultaCompleta()
            .AsNoTracking()
            .FirstOrDefaultAsync(i =>
                i.Id == id &&
                i.Inscricao.ParticipanteId == participanteId);

        if (ingresso == null)
        {
            return NotFound(new
            {
                mensagem = "Ingresso não encontrado."
            });
        }

        return Ok(
            InscricaoService.MapearIngresso(ingresso));
    }

    // GET: api/Ingressos/1/qrcode
    [HttpGet("{id:int}/qrcode")]
    [ProducesResponseType(
        typeof(FileContentResult), 200, "image/png")]
    [ResponseCache(
        NoStore = true,
        Location = ResponseCacheLocation.None)]
    public async Task<IActionResult> GerarQrCode(int id)
    {
        var usuario = await _usuarioAtual.ObterAsync();

        if (usuario == null ||
            usuario.Perfil != PerfilUsuario.Participante ||
            !usuario.ParticipanteId.HasValue)
        {
            return Forbid();
        }

        var participanteId =
            usuario.ParticipanteId.Value;

        var ingresso = await _context.Ingressos
            .AsNoTracking()
            .Include(i => i.Inscricao)
                .ThenInclude(i => i.Evento)
            .FirstOrDefaultAsync(i =>
                i.Id == id &&
                i.Inscricao.ParticipanteId == participanteId);

        if (ingresso == null)
        {
            return NotFound(new
            {
                mensagem = "Ingresso não encontrado."
            });
        }

        if (ingresso.Status != StatusIngresso.Valido ||
            ingresso.Inscricao.Status !=
                StatusInscricao.Confirmada)
        {
            return Conflict(new
            {
                mensagem =
                    "O ingresso não está disponível para utilização."
            });
        }

        if (ingresso.Inscricao.Evento.Status !=
                StatusEvento.Publicado ||
            ingresso.Inscricao.Evento.DataFim < DateTime.Now)
        {
            return Conflict(new
            {
                mensagem =
                    "O evento não está disponível para check-in."
            });
        }

        using var gerador = new QRCodeGenerator();

        using var dadosQrCode = gerador.CreateQrCode(
            ingresso.Codigo,
            QRCodeGenerator.ECCLevel.Q);

        using var qrCode = new PngByteQRCode(dadosQrCode);

        byte[] imagem = qrCode.GetGraphic(10);

        return File(imagem, "image/png");
    }

    private IQueryable<Ingresso> ConsultaCompleta()
    {
        return _context.Ingressos
            .Include(i => i.Inscricao)
                .ThenInclude(i => i.Evento)
            .Include(i => i.Inscricao)
                .ThenInclude(i => i.Participante)
            .Include(i => i.Inscricao)
                .ThenInclude(i => i.LoteIngresso)
            .Include(i => i.CheckIn);
    }
}