using System.Security.Claims;
using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Services;

public class UsuarioAtualService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly EventMasterDbContext _context;

    public UsuarioAtualService(
        IHttpContextAccessor httpContextAccessor,
        EventMasterDbContext context)
    {
        _httpContextAccessor = httpContextAccessor;
        _context = context;
    }

    public async Task<Usuario?> ObterAsync()
    {
        var principal =
            _httpContextAccessor.HttpContext?.User;

        if (principal?.Identity?.IsAuthenticated != true)
            return null;

        var identificador = principal.FindFirst(
            ClaimTypes.NameIdentifier
        )?.Value;

        if (!int.TryParse(identificador, out int usuarioId))
            return null;

        return await _context.Usuarios
            .AsNoTracking()
            .FirstOrDefaultAsync(
                u => u.Id == usuarioId && u.Ativo
            );
    }

    public async Task<bool> PodeGerenciarEventoAsync(
        int eventoId)
    {
        var usuario = await ObterAsync();

        if (usuario == null)
            return false;

        if (usuario.Perfil == PerfilUsuario.Administrador)
        {
            return await _context.Eventos
                .AnyAsync(e => e.Id == eventoId);
        }

        if (usuario.Perfil != PerfilUsuario.Organizador ||
            !usuario.OrganizadorId.HasValue)
        {
            return false;
        }

        return await _context.Eventos.AnyAsync(
            e => e.Id == eventoId &&
                 e.OrganizadorId == usuario.OrganizadorId.Value
        );
    }
}