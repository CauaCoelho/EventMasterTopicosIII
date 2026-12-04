using EventMaster.Data.Context;
using EventMaster.Domain.Enums;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Administrador,Organizador")]
public class IndicadoresController(EventMasterDbContext context, UsuarioAtualService usuarioAtual) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Obter(CancellationToken ct)
    {
        var usuario = await usuarioAtual.ObterAsync();
        if (usuario == null) return Unauthorized();
        var eventos = context.Eventos.AsNoTracking();
        if (usuario.Perfil != PerfilUsuario.Administrador)
        {
            if (usuario.Perfil != PerfilUsuario.Organizador || !usuario.OrganizadorId.HasValue) return Forbid();
            eventos = eventos.Where(e => e.OrganizadorId == usuario.OrganizadorId.Value);
        }
        var ids = eventos.Select(e => e.Id);
        var inscricoes = context.Inscricoes.AsNoTracking().Where(i => ids.Contains(i.EventoId));
        var agora = DateTime.Now;
        return Ok(new
        {
            eventos = await eventos.CountAsync(ct),
            publicados = await eventos.CountAsync(e => e.Status == StatusEvento.Publicado && e.DataFim > agora, ct),
            inscricoesConfirmadas = await inscricoes.CountAsync(i => i.Status == StatusInscricao.Confirmada, ct),
            presencas = await context.CheckIns.CountAsync(c => ids.Contains(c.Ingresso.Inscricao.EventoId), ct),
            certificados = await context.Certificados.CountAsync(c => ids.Contains(c.CheckIn.Ingresso.Inscricao.EventoId), ct)
        });
    }
}