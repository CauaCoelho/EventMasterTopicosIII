using System.Data;
using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.LoteIngresso;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LotesIngressoController : ControllerBase
{
    private readonly EventMasterDbContext _context;
    private readonly UsuarioAtualService _usuarioAtual;

    public LotesIngressoController(
        EventMasterDbContext context,
        UsuarioAtualService usuarioAtual)
    {
        _context = context;
        _usuarioAtual = usuarioAtual;
    }

    // GET: api/LotesIngresso/evento/1
    [AllowAnonymous]
    [HttpGet("evento/{eventoId:int}")]
    public async Task<IActionResult> ListarPorEvento(
        int eventoId)
    {
        var evento = await _context.Eventos
            .AsNoTracking()
            .FirstOrDefaultAsync(e => e.Id == eventoId);

        if (evento == null)
            return NotFound(new
            {
                mensagem = "Evento não encontrado."
            });

        var podeGerenciar =
            await _usuarioAtual.PodeGerenciarEventoAsync(
                eventoId);

        if (!podeGerenciar &&
            evento.Status != StatusEvento.Publicado)
        {
            return NotFound(new
            {
                mensagem = "Evento não encontrado."
            });
        }

        var consulta = _context.LotesIngresso
            .AsNoTracking()
            .Include(l => l.Evento)
            .Where(l => l.EventoId == eventoId);

        if (!podeGerenciar)
            consulta = consulta.Where(l => l.Ativo);

        var lotes = await consulta
            .OrderBy(l => l.DataInicio)
            .ToListAsync();

        return Ok(lotes.Select(MapearResposta));
    }

    // GET: api/LotesIngresso/1
    [AllowAnonymous]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> ObterPorId(int id)
    {
        var lote = await _context.LotesIngresso
            .AsNoTracking()
            .Include(l => l.Evento)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lote == null)
            return NotFound(new
            {
                mensagem = "Lote não encontrado."
            });

        var podeGerenciar =
            await _usuarioAtual.PodeGerenciarEventoAsync(
                lote.EventoId);

        if (!podeGerenciar &&
            (!lote.Ativo ||
             lote.Evento.Status != StatusEvento.Publicado))
        {
            return NotFound(new
            {
                mensagem = "Lote não encontrado."
            });
        }

        return Ok(MapearResposta(lote));
    }

    // POST: api/LotesIngresso
    [Authorize(Roles = "Administrador,Organizador")]
    [HttpPost]
    public async Task<IActionResult> Criar(
        LoteIngressoCreateDTO dto)
    {
        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var evento = await _context.Eventos
            .FirstOrDefaultAsync(
                e => e.Id == dto.EventoId);

        if (evento == null)
            return NotFound(new
            {
                mensagem = "Evento não encontrado."
            });

        if (!await _usuarioAtual.PodeGerenciarEventoAsync(
            evento.Id))
        {
            return Forbid();
        }

        if (!PodeGerenciarLotes(evento))
            return Conflict(new
            {
                mensagem =
                    "O evento não permite novos lotes."
            });

        if (dto.Preco != 0) return BadRequest(new { mensagem = "Somente lotes gratuitos são suportados nesta versão." });
        if (dto.DataInicio == default || dto.DataFim == default || dto.DataInicio >= dto.DataFim)
            return BadRequest(new { mensagem = "O início das vendas deve ser anterior ao fim." });
        if (dto.DataFim > evento.DataInicio)
            return BadRequest(new { mensagem = "As vendas devem terminar até o início do evento: " + evento.DataInicio.ToString("dd/MM/yyyy HH:mm") });
        if (dto.DataFim <= DateTime.Now)
            return BadRequest(new { mensagem = "O fim das vendas deve estar no futuro. Horário do servidor: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") });

        var quantidadeReservada =
            await QuantidadeReservadaAsync(evento.Id);

        if (quantidadeReservada +
            dto.QuantidadeDisponivel > evento.Capacidade)
        {
            return BadRequest(new
            {
                mensagem =
                    "A quantidade de ingressos excede " +
                    "a capacidade disponível do evento."
            });
        }

        try
        {
            var lote = LoteIngresso.Criar(
                dto.Nome,
                dto.Preco,
                dto.QuantidadeDisponivel,
                dto.DataInicio,
                dto.DataFim,
                evento.Id);

            _context.LotesIngresso.Add(lote);

            await _context.SaveChangesAsync();
            await transacao.CommitAsync();

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = lote.Id },
                MapearResposta(lote));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new
            {
                mensagem = ex.Message
            });
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                mensagem =
                    "Não foi possível salvar o lote. " +
                    "Consulte os dados e tente novamente."
            });
        }
    }

    // PUT: api/LotesIngresso/1
    [Authorize(Roles = "Administrador,Organizador")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(
        int id,
        LoteIngressoUpdateDTO dto)
    {
        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var lote = await _context.LotesIngresso
            .Include(l => l.Evento)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lote == null)
            return NotFound(new
            {
                mensagem = "Lote não encontrado."
            });

        if (!await _usuarioAtual.PodeGerenciarEventoAsync(
            lote.EventoId))
        {
            return Forbid();
        }

        if (!PodeGerenciarLotes(lote.Evento))
            return Conflict(new
            {
                mensagem =
                    "O evento não permite alterações nos lotes."
            });

        if (dto.Preco != 0) return BadRequest(new { mensagem = "Somente lotes gratuitos são suportados nesta versão." });
        if (dto.DataInicio == default || dto.DataFim == default || dto.DataInicio >= dto.DataFim)
            return BadRequest(new { mensagem = "O início das vendas deve ser anterior ao fim." });
        if (dto.DataFim > lote.Evento.DataInicio)
            return BadRequest(new { mensagem = "As vendas devem terminar até o início do evento: " + lote.Evento.DataInicio.ToString("dd/MM/yyyy HH:mm") });
        if (dto.DataFim <= DateTime.Now)
            return BadRequest(new { mensagem = "O fim das vendas deve estar no futuro. Horário do servidor: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") });

        var quantidadeOutrosLotes =
            await QuantidadeReservadaAsync(
                lote.EventoId,
                lote.Id);

        if (quantidadeOutrosLotes +
            dto.QuantidadeDisponivel >
            lote.Evento.Capacidade)
        {
            return BadRequest(new
            {
                mensagem =
                    "A quantidade de ingressos excede " +
                    "a capacidade do evento."
            });
        }

        try
        {
            lote.Atualizar(
                dto.Nome,
                dto.Preco,
                dto.QuantidadeDisponivel,
                dto.DataInicio,
                dto.DataFim);

            await _context.SaveChangesAsync();
            await transacao.CommitAsync();

            return Ok(MapearResposta(lote));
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
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                mensagem =
                    "Não foi possível atualizar o lote."
            });
        }
    }

    // PATCH: api/LotesIngresso/1/desativar
    [Authorize(Roles = "Administrador,Organizador")]
    [HttpPatch("{id:int}/desativar")]
    public async Task<IActionResult> Desativar(int id)
    {
        await using var transacao =
            await _context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        var lote = await _context.LotesIngresso
            .Include(l => l.Evento)
            .FirstOrDefaultAsync(l => l.Id == id);

        if (lote == null)
            return NotFound(new
            {
                mensagem = "Lote não encontrado."
            });

        if (!await _usuarioAtual.PodeGerenciarEventoAsync(
            lote.EventoId))
        {
            return Forbid();
        }

        if (!lote.Ativo)
            return Conflict(new
            {
                mensagem = "O lote já está inativo."
            });

        lote.Desativar();

        try
        {
            await _context.SaveChangesAsync();
            await transacao.CommitAsync();

            return Ok(MapearResposta(lote));
        }
        catch (DbUpdateException)
        {
            return Conflict(new
            {
                mensagem =
                    "Não foi possível desativar o lote."
            });
        }
    }

    [Authorize(Roles = "Administrador,Organizador")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        await using var transacao = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var lote = await _context.LotesIngresso.Include(l => l.Evento).FirstOrDefaultAsync(l => l.Id == id);
        if (lote == null) return NotFound(new { mensagem = "Lote não encontrado." });
        if (!await _usuarioAtual.PodeGerenciarEventoAsync(lote.EventoId)) return Forbid();
        if (lote.QuantidadeVendida > 0 || await _context.Inscricoes.AnyAsync(i => i.LoteIngressoId == id))
            return Conflict(new { mensagem = "Lote com inscrições não pode ser excluído. Utilize desativar." });
        try
        {
            _context.LotesIngresso.Remove(lote);
            await _context.SaveChangesAsync();
            await transacao.CommitAsync();
            return NoContent();
        }
        catch (DbUpdateException) { return Conflict(new { mensagem = "Lote vinculado ou alterado por outra operação." }); }
    }

    private async Task<int> QuantidadeReservadaAsync(
        int eventoId,
        int? ignorarLoteId = null)
    {
        var consulta = _context.LotesIngresso
            .Where(l => l.EventoId == eventoId);

        if (ignorarLoteId.HasValue)
        {
            consulta = consulta.Where(
                l => l.Id != ignorarLoteId.Value);
        }

        return await consulta.SumAsync(
            l => l.Ativo
                ? l.QuantidadeDisponivel
                : l.QuantidadeVendida);
    }

    private static bool PodeGerenciarLotes(Evento evento)
    {
        return
            (evento.Status == StatusEvento.Rascunho ||
             evento.Status == StatusEvento.Publicado) &&
            evento.DataInicio > DateTime.Now;
    }

    private static LoteIngressoResponseDTO MapearResposta(
        LoteIngresso lote)
    {
        var agora = DateTime.Now;

        return new LoteIngressoResponseDTO
        {
            Id = lote.Id,
            Nome = lote.Nome,
            Preco = lote.Preco,
            QuantidadeDisponivel =
                lote.QuantidadeDisponivel,
            QuantidadeVendida =
                lote.QuantidadeVendida,
            QuantidadeRestante =
                lote.QuantidadeRestante,
            DataInicio = lote.DataInicio,
            DataFim = lote.DataFim,
            Ativo = lote.Ativo,
            EventoId = lote.EventoId,

            DisponivelParaVenda =
                lote.Ativo &&
                lote.Evento.Status ==
                    StatusEvento.Publicado &&
                agora >= lote.DataInicio &&
                agora <= lote.DataFim &&
                agora < lote.Evento.DataInicio &&
                lote.QuantidadeRestante > 0
        };
    }
}