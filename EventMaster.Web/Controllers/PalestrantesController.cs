using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Web.DTOs.Palestrante;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace EventMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador,Organizador")]
    public class PalestrantesController : ControllerBase
    {
        private readonly EventMasterDbContext _context;

        public PalestrantesController(EventMasterDbContext context)
        {
            _context = context;
        }

        // GET: api/palestrantes
        [Authorize(Roles = "Administrador,Organizador")]
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var palestrantes = await _context.Palestrantes
                .AsNoTracking()
                .Select(p => new PalestranteResponseDTO
                {
                    Id = p.Id,
                    Nome = p.Nome,
                    Email = p.Email,
                    Especialidade = p.Especialidade
                })
                .ToListAsync();

            return Ok(palestrantes);
        }

        // GET: api/palestrantes/1
        [Authorize(Roles = "Administrador,Organizador")]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var palestrante = await _context.Palestrantes
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);

            if (palestrante == null)
                return NotFound(new
                {
                    mensagem = "Palestrante não encontrado."
                });

            return Ok(MapearResposta(palestrante));
        }

        // POST: api/palestrantes
        [Authorize(Roles = "Administrador")]
        [HttpPost]
        public async Task<IActionResult> Criar(PalestranteCreateDTO dto)
        {
            try
            {
                string email = dto.Email.Trim().ToLowerInvariant();

                bool emailExiste = await _context.Palestrantes
                    .AnyAsync(p => p.Email == email);

                if (emailExiste)
                    return BadRequest(new
                    {
                        mensagem = "Já existe um palestrante cadastrado com este e-mail."
                    });

                var palestrante = Palestrante.Criar(
                    dto.Nome,
                    dto.Email,
                    dto.Especialidade
                );

                _context.Palestrantes.Add(palestrante);

                await _context.SaveChangesAsync();

                return CreatedAtAction(
                    nameof(ObterPorId),
                    new { id = palestrante.Id },
                    MapearResposta(palestrante)
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // PUT: api/palestrantes/1
        [Authorize(Roles = "Administrador")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(
            int id,
            PalestranteUpdateDTO dto)
        {
            var palestrante = await _context.Palestrantes
                .FirstOrDefaultAsync(p => p.Id == id);

            if (palestrante == null)
                return NotFound(new
                {
                    mensagem = "Palestrante não encontrado."
                });

            try
            {
                string email = dto.Email.Trim().ToLowerInvariant();

                bool emailExiste = await _context.Palestrantes
                    .AnyAsync(p => p.Email == email && p.Id != id);

                if (emailExiste)
                    return BadRequest(new
                    {
                        mensagem = "Este e-mail já está sendo utilizado por outro palestrante."
                    });

                palestrante.Atualizar(
                    dto.Nome,
                    dto.Email,
                    dto.Especialidade
                );

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // DELETE: api/palestrantes/1
        [Authorize(Roles = "Administrador")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var palestrante = await _context.Palestrantes
                .FirstOrDefaultAsync(p => p.Id == id);

            if (palestrante == null)
                return NotFound(new
                {
                    mensagem = "Palestrante não encontrado."
                });

            if (await _context.EventoPalestrantes.AnyAsync(ep => ep.PalestranteId == id))
                return Conflict(new
                {
                    mensagem = "Não é possível excluir um palestrante que possui participações em eventos."
                });

            _context.Palestrantes.Remove(palestrante);

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateException) { return Conflict(new { mensagem = "Registro vinculado ou alterado por outra operação." }); }

            return NoContent();
        }

        private static PalestranteResponseDTO MapearResposta(
            Palestrante palestrante)
        {
            return new PalestranteResponseDTO
            {
                Id = palestrante.Id,
                Nome = palestrante.Nome,
                Email = palestrante.Email,
                Especialidade = palestrante.Especialidade
            };
        }
    }
}