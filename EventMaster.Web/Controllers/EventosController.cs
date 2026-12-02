using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Web.DTOs.Evento;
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
                     OrganizadorId = e.OrganizadorId,
                     LocalEventoId = e.LocalEventoId,
                     CategoriaEventoId = e.CategoriaEventoId,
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
                var erroRelacionamentos = await ValidarRelacionamentosAsync(
                    dto.OrganizadorId,
                    dto.LocalEventoId,
                    dto.CategoriaEventoId,
                    dto.Capacidade);

                if (erroRelacionamentos != null)
                    return BadRequest(new { mensagem = erroRelacionamentos });

                var evento = Evento.Criar(
                    dto.Nome,
                    dto.Descricao,
                    dto.DataInicio,
                    dto.DataFim,
                    dto.Capacidade,
                    dto.OrganizadorId,
                    dto.LocalEventoId,
                    dto.CategoriaEventoId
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
                var erroRelacionamentos = await ValidarRelacionamentosAsync(
                    dto.OrganizadorId,
                    dto.LocalEventoId,
                    dto.CategoriaEventoId,
                    dto.Capacidade);

                if (erroRelacionamentos != null)
                    return BadRequest(new { mensagem = erroRelacionamentos });

                evento.Atualizar(
                    dto.Nome,
                    dto.Descricao,
                    dto.DataInicio,
                    dto.DataFim,
                    dto.Capacidade,
                    dto.OrganizadorId,
                    dto.LocalEventoId,
                    dto.CategoriaEventoId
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
                OrganizadorId = evento.OrganizadorId,
                LocalEventoId = evento.LocalEventoId,
                CategoriaEventoId = evento.CategoriaEventoId,
                Status = evento.Status
            };
        }

        private async Task<string?> ValidarRelacionamentosAsync(
    int organizadorId,
    int localEventoId,
    int categoriaEventoId,
    int capacidadeEvento)
        {
            if (!await _context.Organizadores
                .AnyAsync(o => o.Id == organizadorId))
            {
                return $"Organizador com ID {organizadorId} não encontrado.";
            }

            var local = await _context.LocaisEvento
                .FirstOrDefaultAsync(l => l.Id == localEventoId);

            if (local == null)
            {
                return $"Local de evento com ID {localEventoId} não encontrado.";
            }

            if (!await _context.CategoriasEvento
                .AnyAsync(c => c.Id == categoriaEventoId))
            {
                return $"Categoria de evento com ID {categoriaEventoId} não encontrada.";
            }

            if (capacidadeEvento > local.Capacidade)
            {
                return $"A capacidade do evento ({capacidadeEvento}) " +
                       $"excede a capacidade do local ({local.Capacidade}).";
            }

            return null;
        }
    }
}
