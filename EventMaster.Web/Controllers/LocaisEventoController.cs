using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Web.DTOs.LocalEvento;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace EventMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class LocaisEventoController : ControllerBase
    {
        
       
            private readonly EventMasterDbContext _context;

            public LocaisEventoController(EventMasterDbContext context)
            {
                _context = context;
            }

            // GET: api/locaisevento
            [AllowAnonymous]
            [HttpGet]
            public async Task<IActionResult> Listar()
            {
                var locais = await _context.LocaisEvento
                    .AsNoTracking()
                    .Select(l => new LocalEventoResponseDTO
                    {
                        Id = l.Id,
                        Nome = l.Nome,
                        Logradouro = l.Logradouro,
                        Numero = l.Numero,
                        Complemento = l.Complemento,
                        Bairro = l.Bairro,
                        Cidade = l.Cidade,
                        Estado = l.Estado,
                        CEP = l.CEP,
                        Capacidade = l.Capacidade
                    })
                    .ToListAsync();

                return Ok(locais);
            }

            // GET: api/locaisevento/1
            [AllowAnonymous]
            [HttpGet("{id:int}")]
            public async Task<IActionResult> ObterPorId(int id)
            {
                var local = await _context.LocaisEvento
                    .AsNoTracking()
                    .FirstOrDefaultAsync(l => l.Id == id);

                if (local == null)
                    return NotFound(new
                    {
                        mensagem = "Local de evento não encontrado."
                    });

                return Ok(MapearResposta(local));
            }

            // POST: api/locaisevento
            [HttpPost]
            public async Task<IActionResult> Criar(LocalEventoCreateDTO dto)
            {
                try
                {
                    var local = LocalEvento.Criar(
                        dto.Nome,
                        dto.Logradouro,
                        dto.Numero,
                        dto.Complemento,
                        dto.Bairro,
                        dto.Cidade,
                        dto.Estado,
                        dto.CEP,
                        dto.Capacidade
                    );

                    _context.LocaisEvento.Add(local);

                    await _context.SaveChangesAsync();

                    return CreatedAtAction(
                        nameof(ObterPorId),
                        new { id = local.Id },
                        MapearResposta(local)
                    );
                }
                catch (ArgumentException ex)
                {
                    return BadRequest(new { mensagem = ex.Message });
                }
            }

            // PUT: api/locaisevento/1
            [HttpPut("{id:int}")]
            public async Task<IActionResult> Atualizar(
                int id,
                LocalEventoUpdateDTO dto)
            {
                var local = await _context.LocaisEvento
                    .FirstOrDefaultAsync(l => l.Id == id);

                if (local == null)
                    return NotFound(new
                    {
                        mensagem = "Local de evento não encontrado."
                    });

                try
                {
                    local.Atualizar(
                        dto.Nome,
                        dto.Logradouro,
                        dto.Numero,
                        dto.Complemento,
                        dto.Bairro,
                        dto.Cidade,
                        dto.Estado,
                        dto.CEP,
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

            // DELETE: api/locaisevento/1
            [HttpDelete("{id:int}")]
            public async Task<IActionResult> Excluir(int id)
            {
                var local = await _context.LocaisEvento
                    .FirstOrDefaultAsync(l => l.Id == id);

                if (local == null)
                    return NotFound(new
                    {
                        mensagem = "Local de evento não encontrado."
                    });

                bool possuiEventos = await _context.Eventos
                    .AnyAsync(e => e.LocalEventoId == id);

                if (possuiEventos)
                    return BadRequest(new
                    {
                        mensagem = "Não é possível excluir um local que possui eventos cadastrados."
                    });

                _context.LocaisEvento.Remove(local);

                await _context.SaveChangesAsync();

                return NoContent();
            }

            private static LocalEventoResponseDTO MapearResposta(
                LocalEvento local)
            {
                return new LocalEventoResponseDTO
                {
                    Id = local.Id,
                    Nome = local.Nome,
                    Logradouro = local.Logradouro,
                    Numero = local.Numero,
                    Complemento = local.Complemento,
                    Bairro = local.Bairro,
                    Cidade = local.Cidade,
                    Estado = local.Estado,
                    CEP = local.CEP,
                    Capacidade = local.Capacidade
                };
            }
        }
}
