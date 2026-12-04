using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Web.DTOs.CategoriaEvento;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace EventMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class CategoriasEventoController : ControllerBase
    {
        private readonly EventMasterDbContext _context;

        public CategoriasEventoController(EventMasterDbContext context)
        {
            _context = context;
        }

        // GET: api/categoriasevento
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var categorias = await _context.CategoriasEvento
                .AsNoTracking()
                .Select(c => new CategoriaEventoResponseDTO
                {
                    Id = c.Id,
                    Nome = c.Nome,
                    Descricao = c.Descricao
                })
                .ToListAsync();

            return Ok(categorias);
        }

        // GET: api/categoriasevento/1
        [AllowAnonymous]
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var categoria = await _context.CategoriasEvento
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return NotFound(new
                {
                    mensagem = "Categoria não encontrada."
                });

            return Ok(MapearResposta(categoria));
        }

        // POST: api/categoriasevento
        [HttpPost]
        public async Task<IActionResult> Criar(CategoriaEventoCreateDTO dto)
        {
            try
            {
                bool nomeExiste = await _context.CategoriasEvento
                    .AnyAsync(c => c.Nome == dto.Nome);

                if (nomeExiste)
                    return BadRequest(new
                    {
                        mensagem = "Já existe uma categoria com este nome."
                    });

                var categoria = CategoriaEvento.Criar(
                    dto.Nome,
                    dto.Descricao
                );

                _context.CategoriasEvento.Add(categoria);

                await _context.SaveChangesAsync();

                return CreatedAtAction(
                    nameof(ObterPorId),
                    new { id = categoria.Id },
                    MapearResposta(categoria)
                );
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // PUT: api/categoriasevento/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(
            int id,
            CategoriaEventoUpdateDTO dto)
        {
            var categoria = await _context.CategoriasEvento
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return NotFound(new
                {
                    mensagem = "Categoria não encontrada."
                });

            try
            {
                bool nomeExiste = await _context.CategoriasEvento
                    .AnyAsync(c => c.Nome == dto.Nome && c.Id != id);

                if (nomeExiste)
                    return BadRequest(new
                    {
                        mensagem = "Este nome já está sendo utilizado por outra categoria."
                    });

                categoria.Atualizar(
                    dto.Nome,
                    dto.Descricao
                );

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // DELETE: api/categoriasevento/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var categoria = await _context.CategoriasEvento
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return NotFound(new
                {
                    mensagem = "Categoria não encontrada."
                });

            bool possuiEventos = await _context.Eventos
                .AnyAsync(e => e.CategoriaEventoId == id);

            if (possuiEventos)
                return Conflict(new
                {
                    mensagem = "Não é possível excluir uma categoria que possui eventos cadastrados."
                });

            _context.CategoriasEvento.Remove(categoria);

            try { await _context.SaveChangesAsync(); }
            catch (DbUpdateException) { return Conflict(new { mensagem = "Registro vinculado ou alterado por outra operação." }); }

            return NoContent();
        }

        private static CategoriaEventoResponseDTO MapearResposta(
            CategoriaEvento categoria)
        {
            return new CategoriaEventoResponseDTO
            {
                Id = categoria.Id,
                Nome = categoria.Nome,
                Descricao = categoria.Descricao
            };
        }
    }
}