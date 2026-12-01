using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Web.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventosController : ControllerBase
    {
        private readonly EventMasterDbContext _context;

        public EventosController(EventMasterDbContext context)
        {
            _context = context;
        }

        // GET: api/eventos
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<EventoResponseDTO>), 200)]
        public async Task<IActionResult> Listar()
        {
            var eventos = await _context.Eventos
                .AsNoTracking()
                .Select(e => new EventoResponseDTO
                {
                    Id = e.Id,
                    Nome = e.Nome,
                    Descricao = e.Descricao,
                    DataInicio = e.DataInicio,
                    DataFim = e.DataFim,
                    Capacidade = e.Capacidade,
                    Status = e.Status
                })
                .ToListAsync();

            return Ok(eventos);
        }

        // GET: api/eventos/1
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(EventoResponseDTO), 200)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var evento = await _context.Eventos
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evento == null)
                return NotFound(new
                {
                    mensagem = "Evento não encontrado."
                });

            return Ok(MapearResposta(evento));
        }

        // POST: api/eventos
        [HttpPost]
        [ProducesResponseType(typeof(EventoResponseDTO), 201)]
        [ProducesResponseType(400)]
        public async Task<IActionResult> Criar(EventoCreateDTO dto)
        {
            try
            {
                var evento = Evento.Criar(
                    dto.Nome,
                    dto.Descricao,
                    dto.DataInicio,
                    dto.DataFim,
                    dto.Capacidade
                );

                _context.Eventos.Add(evento);

                await _context.SaveChangesAsync();

                var resposta = MapearResposta(evento);

                return CreatedAtAction(
                    nameof(ObterPorId),
                    new { id = evento.Id },
                    resposta
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // PUT: api/eventos/1
        [HttpPut("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(400)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Atualizar(
            int id,
            EventoUpdateDTO dto)
        {
            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evento == null)
                return NotFound(new
                {
                    mensagem = "Evento não encontrado."
                });

            try
            {
                evento.Atualizar(
                    dto.Nome,
                    dto.Descricao,
                    dto.DataInicio,
                    dto.DataFim,
                    dto.Capacidade
                );

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // DELETE: api/eventos/1
        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(404)]
        public async Task<IActionResult> Excluir(int id)
        {
            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evento == null)
                return NotFound(new
                {
                    mensagem = "Evento não encontrado."
                });

            _context.Eventos.Remove(evento);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static EventoResponseDTO MapearResposta(Evento evento)
        {
            return new EventoResponseDTO
            {
                Id = evento.Id,
                Nome = evento.Nome,
                Descricao = evento.Descricao,
                DataInicio = evento.DataInicio,
                DataFim = evento.DataFim,
                Capacidade = evento.Capacidade,
                Status = evento.Status
            };
        }
    }
}
