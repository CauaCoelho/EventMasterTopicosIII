using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Data.Seed;

public static class UsuarioSeed
{
    public static async Task InicializarAsync(
        EventMasterDbContext context,
        Func<Usuario, string, string> gerarHash,
        string senhaAdministrador,
        string senhaOrganizador)
    {
        await using var transacao =
            await context.Database.BeginTransactionAsync();

        const string emailAdministrador =
            "admin@eventmaster.com";

        const string emailOrganizador =
            "organizador@eventmaster.com";

        // Administrador
        var administradorExiste = await context.Usuarios
            .AnyAsync(u => u.Email == emailAdministrador);

        if (!administradorExiste)
        {
            var administrador = Usuario.Criar(
                "Administrador EventMaster",
                emailAdministrador,
                "TEMPORARIO",
                PerfilUsuario.Administrador
            );

            administrador.AtualizarSenha(
                gerarHash(administrador, senhaAdministrador)
            );

            context.Usuarios.Add(administrador);
        }

        // Organizador
        var organizadorExiste = await context.Usuarios
            .AnyAsync(u => u.Email == emailOrganizador);

        if (!organizadorExiste)
        {
            var organizador = await context.Organizadores
                .FirstOrDefaultAsync(
                    o => o.Email == emailOrganizador
                );

            if (organizador == null)
            {
                organizador = Organizador.Criar(
                    "Organizador EventMaster",
                    emailOrganizador,
                    null
                );

                context.Organizadores.Add(organizador);

                await context.SaveChangesAsync();
            }

            var usuarioOrganizador = Usuario.Criar(
                organizador.Nome,
                emailOrganizador,
                "TEMPORARIO",
                PerfilUsuario.Organizador,
                organizadorId: organizador.Id
            );

            usuarioOrganizador.AtualizarSenha(
                gerarHash(
                    usuarioOrganizador,
                    senhaOrganizador
                )
            );

            context.Usuarios.Add(usuarioOrganizador);
        }

        await context.SaveChangesAsync();

        await transacao.CommitAsync();
    }
}