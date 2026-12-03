using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.EventoPalestrante;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventoPalestrantesController : ControllerBase
    {
        private readonly EventMasterDbContext _context;
        private readonly UsuarioAtualService _usuarioAtual;

        public EventoPalestrantesController(
            EventMasterDbContext context,
            UsuarioAtualService usuarioAtual)
        {
            _context = context;
            _usuarioAtual = usuarioAtual;
        }

        [AllowAnonymous]
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventoPalestranteResponseDTO>>>
            Listar()
        {
            var usuario = await _usuarioAtual.ObterAsync();

            var consulta = _context.EventoPalestrantes
                .AsNoTracking()
                .Include(ep => ep.Evento)
                .Include(ep => ep.Palestrante)
                .AsQueryable();

            if (usuario?.Perfil == PerfilUsuario.Administrador)
            {
                // Administrador consulta todas as associações.
            }
            else if (usuario?.Perfil == PerfilUsuario.Organizador)
            {
                var organizadorId = usuario.OrganizadorId;

                consulta = consulta.Where(ep =>
                    ep.Evento.Status == StatusEvento.Publicado ||
                    ep.Evento.OrganizadorId == organizadorId);
            }
            else
            {
                consulta = consulta.Where(ep =>
                    ep.Evento.Status == StatusEvento.Publicado);
            }

            var associacoes = await consulta.ToListAsync();

            return Ok(associacoes.Select(MapearResposta));
        }

        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EventoPalestranteResponseDTO>>
            BuscarPorId(int id)
        {
            var associacao = await _context.EventoPalestrantes
                .AsNoTracking()
                .Include(ep => ep.Evento)
                .Include(ep => ep.Palestrante)
                .FirstOrDefaultAsync(ep => ep.Id == id);

            if (associacao == null)
                return NotFound(new
                {
                    mensagem = "Associação não encontrada."
                });

            if (associacao.Evento.Status != StatusEvento.Publicado &&
                !await _usuarioAtual.PodeGerenciarEventoAsync(
                    associacao.EventoId))
            {
                return NotFound(new
                {
                    mensagem = "Associação não encontrada."
                });
            }

            return Ok(MapearResposta(associacao));
        }

        [Authorize(Roles = "Organizador,Administrador")]
        [HttpPost]
        public async Task<ActionResult<EventoPalestranteResponseDTO>>
            Criar(EventoPalestranteCreateDTO dto)
        {
            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == dto.EventoId);

            if (evento == null)
                return NotFound(new
                {
                    mensagem = "Evento não encontrado."
                });

            if (!await _usuarioAtual.PodeGerenciarEventoAsync(dto.EventoId))
                return Forbid();

            if (evento.Status != StatusEvento.Rascunho)
                return Conflict(new
                {
                    mensagem = "A programação somente pode ser alterada em eventos em rascunho."
                });

            var palestranteExiste = await _context.Palestrantes
                .AnyAsync(p => p.Id == dto.PalestranteId);

            if (!palestranteExiste)
                return BadRequest(new
                {
                    mensagem = "O palestrante informado não existe."
                });

            var associacaoExiste = await _context.EventoPalestrantes
                .AnyAsync(ep =>
                    ep.EventoId == dto.EventoId &&
                    ep.PalestranteId == dto.PalestranteId);

            if (associacaoExiste)
                return Conflict(new
                {
                    mensagem = "Este palestrante já está associado ao evento."
                });

            if (dto.DataInicio < evento.DataInicio ||
                dto.DataFim > evento.DataFim)
            {
                return BadRequest(new
                {
                    mensagem = "A palestra deve ocorrer dentro do período do evento."
                });
            }

            try
            {
                var associacao = EventoPalestrante.Criar(
                    dto.EventoId,
                    dto.PalestranteId,
                    dto.TemaApresentacao,
                    dto.DataInicio,
                    dto.DataFim);

                _context.EventoPalestrantes.Add(associacao);
                await _context.SaveChangesAsync();

                var resposta = await _context.EventoPalestrantes
                    .AsNoTracking()
                    .Include(ep => ep.Evento)
                    .Include(ep => ep.Palestrante)
                    .FirstAsync(ep => ep.Id == associacao.Id);

                return CreatedAtAction(
                    nameof(BuscarPorId),
                    new { id = associacao.Id },
                    MapearResposta(resposta));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensagem = "Não foi possível registrar a associação."
                });
            }
        }

        [Authorize(Roles = "Organizador,Administrador")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(
            int id,
            EventoPalestranteUpdateDTO dto)
        {
            var associacao = await _context.EventoPalestrantes
                .Include(ep => ep.Evento)
                .FirstOrDefaultAsync(ep => ep.Id == id);

            if (associacao == null)
                return NotFound(new
                {
                    mensagem = "Associação não encontrada."
                });

            if (!await _usuarioAtual.PodeGerenciarEventoAsync(
                associacao.EventoId))
            {
                return Forbid();
            }

            if (associacao.Evento.Status != StatusEvento.Rascunho)
                return Conflict(new
                {
                    mensagem = "A programação somente pode ser alterada em eventos em rascunho."
                });

            if (dto.DataInicio < associacao.Evento.DataInicio ||
                dto.DataFim > associacao.Evento.DataFim)
            {
                return BadRequest(new
                {
                    mensagem = "A palestra deve ocorrer dentro do período do evento."
                });
            }

            try
            {
                associacao.Atualizar(
                    dto.TemaApresentacao,
                    dto.DataInicio,
                    dto.DataFim);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [Authorize(Roles = "Organizador,Administrador")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var associacao = await _context.EventoPalestrantes
                .Include(ep => ep.Evento)
                .FirstOrDefaultAsync(ep => ep.Id == id);

            if (associacao == null)
                return NotFound(new
                {
                    mensagem = "Associação não encontrada."
                });

            if (!await _usuarioAtual.PodeGerenciarEventoAsync(
                associacao.EventoId))
            {
                return Forbid();
            }

            if (associacao.Evento.Status != StatusEvento.Rascunho)
                return Conflict(new
                {
                    mensagem = "A programação somente pode ser alterada em eventos em rascunho."
                });

            _context.EventoPalestrantes.Remove(associacao);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static EventoPalestranteResponseDTO MapearResposta(
            EventoPalestrante ep)
        {
            return new EventoPalestranteResponseDTO
            {
                Id = ep.Id,
                EventoId = ep.EventoId,
                NomeEvento = ep.Evento.Nome,
                PalestranteId = ep.PalestranteId,
                NomePalestrante = ep.Palestrante.Nome,
                TemaApresentacao = ep.TemaApresentacao,
                DataInicio = ep.DataInicio,
                DataFim = ep.DataFim
            };
        }
    }
}