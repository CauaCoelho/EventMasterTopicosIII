using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Web.DTOs.EventoPalestrante;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventoPalestrantesController : ControllerBase
    {
        private readonly EventMasterDbContext _context;

        public EventoPalestrantesController(
            EventMasterDbContext context)
        {
            _context = context;
        }

        // GET: api/EventoPalestrantes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<EventoPalestranteResponseDTO>>>
            Listar()
        {
            var associacoes = await _context.EventoPalestrantes
                .AsNoTracking()
                .Include(ep => ep.Evento)
                .Include(ep => ep.Palestrante)
                .Select(ep => MapearResposta(ep))
                .ToListAsync();

            return Ok(associacoes);
        }

        // GET: api/EventoPalestrantes/5
        [HttpGet("{id}")]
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

            return Ok(MapearResposta(associacao));
        }

        // POST: api/EventoPalestrantes
        [HttpPost]
        public async Task<ActionResult<EventoPalestranteResponseDTO>>
            Criar(EventoPalestranteCreateDTO dto)
        {
            var eventoExiste = await _context.Eventos
                .AnyAsync(e => e.Id == dto.EventoId);

            if (!eventoExiste)
                return BadRequest(new
                {
                    mensagem = "O evento informado não existe."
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
                return BadRequest(new
                {
                    mensagem = "Este palestrante já está associado ao evento."
                });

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
        }

        // PUT: api/EventoPalestrantes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Atualizar(
            int id,
            EventoPalestranteUpdateDTO dto)
        {
            var associacao = await _context.EventoPalestrantes
                .FirstOrDefaultAsync(ep => ep.Id == id);

            if (associacao == null)
                return NotFound(new
                {
                    mensagem = "Associação não encontrada."
                });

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

        // DELETE: api/EventoPalestrantes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var associacao = await _context.EventoPalestrantes
                .FirstOrDefaultAsync(ep => ep.Id == id);

            if (associacao == null)
                return NotFound(new
                {
                    mensagem = "Associação não encontrada."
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
