using System.Data;
using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.CheckIn;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers;

[ApiController]
[Authorize(Roles = "Administrador,Organizador")]
[Route("api/[controller]")]
public class CheckInController : ControllerBase
{
    private readonly EventMasterDbContext _context;
    private readonly UsuarioAtualService _usuarioAtual;

    public CheckInController(
        EventMasterDbContext context,
        UsuarioAtualService usuarioAtual)
    {
        _context = context;
        _usuarioAtual = usuarioAtual;
    }

    // POST: api/CheckIn
    [HttpPost]
    public async Task<IActionResult> Registrar(
        CheckInCreateDTO dto)
    {
        try
        {
            await using var transacao =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var usuario = await _usuarioAtual.ObterAsync();

            if (usuario == null)
                return Forbid();

            var evento = await _context.Eventos
                .FirstOrDefaultAsync(
                    e => e.Id == dto.EventoId);

            if (evento == null)
            {
                return NotFound(new
                {
                    mensagem = "Evento não encontrado."
                });
            }

            if (!await _usuarioAtual
                .PodeGerenciarEventoAsync(evento.Id))
            {
                return Forbid();
            }

            var codigo = dto.Codigo
                .Trim()
                .ToUpperInvariant();

            var ingresso = await _context.Ingressos
                .Include(i => i.Inscricao)
                    .ThenInclude(i => i.Participante)
                .Include(i => i.CheckIn)
                .FirstOrDefaultAsync(i =>
                    i.Codigo == codigo &&
                    i.Inscricao.EventoId == evento.Id);

            if (ingresso == null)
            {
                return NotFound(new
                {
                    mensagem =
                        "Ingresso não encontrado para este evento."
                });
            }

            if (ingresso.CheckIn != null ||
                ingresso.Status == StatusIngresso.Utilizado)
            {
                return Conflict(new
                {
                    mensagem =
                        "Este ingresso já foi utilizado."
                });
            }

            if (ingresso.Status != StatusIngresso.Valido)
            {
                return Conflict(new
                {
                    mensagem = "O ingresso não está válido."
                });
            }

            if (ingresso.Inscricao.Status !=
                StatusInscricao.Confirmada)
            {
                return Conflict(new
                {
                    mensagem =
                        "A inscrição não está confirmada."
                });
            }

            if (evento.Status != StatusEvento.Publicado)
            {
                return Conflict(new
                {
                    mensagem = "O evento não está publicado."
                });
            }

            var agora = DateTime.Now;

            if (agora < evento.DataInicio.AddHours(-2) ||
                agora > evento.DataFim)
            {
                return Conflict(new
                {
                    mensagem =
                        "O evento está fora do período de check-in."
                });
            }

            // Altera o status do ingresso.
            ingresso.Utilizar();

            // Registra a presença.
            var checkIn = CheckIn.Criar(
                ingresso.Id,
                usuario.Nome);

            _context.CheckIns.Add(checkIn);

            // Salva as duas alterações juntas.
            await _context.SaveChangesAsync();

            var resposta = Mapear(checkIn);

            await transacao.CommitAsync();

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = checkIn.Id },
                resposta);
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
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sql &&
                  (sql.Number == 2601 ||
                   sql.Number == 2627 ||
                   sql.Number == 1205))
        {
            return Conflict(new
            {
                mensagem =
                    "Não foi possível registrar a entrada. " +
                    "O ingresso pode já ter sido utilizado. " +
                    "Consulte o registro ou tente novamente."
            });
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            return Conflict(new
            {
                mensagem =
                    "Outra entrada está sendo processada. " +
                    "Tente novamente."
            });
        }
    }

    // GET: api/CheckIn/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var checkIn = await ConsultaCompleta()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (checkIn == null)
        {
            return NotFound(new
            {
                mensagem = "Check-in não encontrado."
            });
        }

        if (!await _usuarioAtual.PodeGerenciarEventoAsync(
            checkIn.Ingresso.Inscricao.EventoId))
        {
            return Forbid();
        }

        return Ok(Mapear(checkIn));
    }

    // GET: api/CheckIn/evento/1
    [HttpGet("evento/{eventoId:int}")]
    public async Task<IActionResult> ListarPorEvento(
        int eventoId)
    {
        var evento = await _context.Eventos
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == eventoId);

        if (evento == null)
        {
            return NotFound(new
            {
                mensagem = "Evento não encontrado."
            });
        }

        if (!await _usuarioAtual.PodeGerenciarEventoAsync(
            eventoId))
        {
            return Forbid();
        }

        var checkIns = await ConsultaCompleta()
            .AsNoTracking()
            .Where(c =>
                c.Ingresso.Inscricao.EventoId == eventoId)
            .OrderByDescending(c => c.DataHoraEntrada)
            .ToListAsync();

        return Ok(checkIns.Select(c => Mapear(c)));
    }

    private IQueryable<CheckIn> ConsultaCompleta()
    {
        return _context.CheckIns
            .Include(c => c.Ingresso)
                .ThenInclude(i => i.Inscricao)
                    .ThenInclude(i => i.Evento)
            .Include(c => c.Ingresso)
                .ThenInclude(i => i.Inscricao)
                    .ThenInclude(i => i.Participante);
    }

    private static CheckInResponseDTO Mapear(
        CheckIn checkIn)
    {
        return new CheckInResponseDTO
        {
            Id = checkIn.Id,

            IngressoId = checkIn.IngressoId,

            InscricaoId =
                checkIn.Ingresso.InscricaoId,

            EventoId =
                checkIn.Ingresso.Inscricao.EventoId,

            NomeEvento =
                checkIn.Ingresso.Inscricao.Evento.Nome,

            ParticipanteId =
                checkIn.Ingresso.Inscricao.ParticipanteId,

            NomeParticipante =
                checkIn.Ingresso.Inscricao.Participante.Nome,

            DataHoraEntrada =
                checkIn.DataHoraEntrada,

            Responsavel =
                checkIn.Responsavel,

            Mensagem =
                "Check-in registrado com sucesso."
        };
    }
}