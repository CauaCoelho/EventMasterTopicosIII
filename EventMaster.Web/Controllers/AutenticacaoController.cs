using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.Autenticacao;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AutenticacaoController : ControllerBase
{
    private readonly EventMasterDbContext _context;
    private readonly TokenService _tokenService;
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public AutenticacaoController(
        EventMasterDbContext context,
        TokenService tokenService)
    {
        _context = context;
        _tokenService = tokenService;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    [HttpPost("cadastro")]
    public async Task<IActionResult> Cadastrar(
        CadastroParticipanteDTO dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        bool emailExiste = await _context.Usuarios
            .AnyAsync(u => u.Email == email);

        if (emailExiste)
        {
            return BadRequest(new
            {
                mensagem = "Já existe uma conta cadastrada com este e-mail."
            });
        }

        bool participanteExiste = await _context.Participantes
            .AnyAsync(p => p.Email == email);

        if (participanteExiste)
        {
            return BadRequest(new
            {
                mensagem = "Já existe um participante com este e-mail."
            });
        }

        try
        {
            await using var transaction =
                await _context.Database.BeginTransactionAsync();

            var participante = Participante.Criar(
                dto.Nome,
                email,
                dto.Telefone,
                dto.CPF
            );

            _context.Participantes.Add(participante);

            await _context.SaveChangesAsync();

            var usuarioTemporario = Usuario.Criar(
                dto.Nome,
                email,
                "TEMPORARIO",
                PerfilUsuario.Participante,
                participanteId: participante.Id
            );

            var senhaHash = _passwordHasher.HashPassword(
                usuarioTemporario,
                dto.Senha
            );

            var usuario = Usuario.Criar(
                dto.Nome,
                email,
                senhaHash,
                PerfilUsuario.Participante,
                participanteId: participante.Id
            );

            _context.Usuarios.Add(usuario);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return Created(
                $"/api/participantes/{participante.Id}",
                new
                {
                    mensagem = "Cadastro realizado com sucesso.",
                    participanteId = participante.Id,
                    usuarioId = usuario.Id
                }
            );
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDTO dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);

        if (usuario == null || !usuario.Ativo)
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        var resultado = _passwordHasher.VerifyHashedPassword(
            usuario,
            usuario.SenhaHash,
            dto.Senha
        );

        if (resultado == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                mensagem = "E-mail ou senha inválidos."
            });
        }

        var token = _tokenService.GerarToken(usuario);

        return Ok(new
        {
            mensagem = "Login realizado com sucesso.",
            token,
            usuario = new
            {
                usuario.Id,
                usuario.Nome,
                usuario.Email,
                usuario.OrganizadorId,
                perfil = usuario.Perfil.ToString()
            }
        });
    }
}