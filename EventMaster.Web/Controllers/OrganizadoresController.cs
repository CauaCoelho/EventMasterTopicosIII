using EventMaster.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Web.DTOs.Organizador;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace EventMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Administrador")]
    public class OrganizadoresController : ControllerBase
    {
        private readonly EventMasterDbContext _context;

        public OrganizadoresController(EventMasterDbContext context)
        {
            _context = context;
        }

        // GET: api/organizadores
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var organizadores = await _context.Organizadores
                .AsNoTracking()
                .Select(o => new OrganizadorResponseDTO
                {
                    Id = o.Id,
                    Nome = o.Nome,
                    Email = o.Email,
                    Telefone = o.Telefone
                })
                .ToListAsync();

            return Ok(organizadores);
        }

        // GET: api/organizadores/1
        [HttpGet("{id:int}")]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var organizador = await _context.Organizadores
                .AsNoTracking()
                .FirstOrDefaultAsync(o => o.Id == id);

            if (organizador == null)
                return NotFound(new
                {
                    mensagem = "Organizador não encontrado."
                });

            return Ok(MapearResposta(organizador));
        }

        // POST: api/organizadores
        [HttpPost]
        public async Task<IActionResult> Criar(OrganizadorCreateDTO dto)
        {
            try
            {
                var email = dto.Email.Trim().ToLowerInvariant();
                await using var transacao = await _context.Database.BeginTransactionAsync(System.Data.IsolationLevel.Serializable);
                bool emailExiste = await _context.Organizadores.AnyAsync(o => o.Email == email) || await _context.Usuarios.AnyAsync(u => u.Email == email);

                if (emailExiste)
                    return BadRequest(new
                    {
                        mensagem = "Já existe um organizador cadastrado com este e-mail."
                    });

                var organizador = Organizador.Criar(
                    dto.Nome,
                    dto.Email,
                    dto.Telefone
                );

                _context.Organizadores.Add(organizador);

                await _context.SaveChangesAsync();

                if (!string.IsNullOrWhiteSpace(dto.Senha))
                {
                    var usuario = Usuario.Criar(organizador.Nome, organizador.Email, "TEMPORARIO", PerfilUsuario.Organizador, organizadorId: organizador.Id);
                    usuario.AtualizarSenha(new PasswordHasher<Usuario>().HashPassword(usuario, dto.Senha));
                    _context.Usuarios.Add(usuario);
                    await _context.SaveChangesAsync();
                }
                await transacao.CommitAsync();
                var resposta = MapearResposta(organizador);

                return CreatedAtAction(
                    nameof(ObterPorId),
                    new { id = organizador.Id },
                    resposta
                );
            }
            catch (DbUpdateException) { return Conflict(new { mensagem = "Registro duplicado ou alterado por outra operação." }); }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // PUT: api/organizadores/1
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(
            int id,
            OrganizadorUpdateDTO dto)
        {
            var organizador = await _context.Organizadores
                .FirstOrDefaultAsync(o => o.Id == id);

            if (organizador == null)
                return NotFound(new
                {
                    mensagem = "Organizador não encontrado."
                });

            try
            {
                bool emailExiste = await _context.Organizadores
                    .AnyAsync(o => o.Email == dto.Email && o.Id != id);

                if (emailExiste)
                    return BadRequest(new
                    {
                        mensagem = "Este e-mail já está sendo utilizado por outro organizador."
                    });

                if (await _context.Usuarios.AnyAsync(u => u.OrganizadorId == id) && (organizador.Email != dto.Email.Trim().ToLowerInvariant() || organizador.Nome != dto.Nome.Trim()))
                    return Conflict(new { mensagem = "Nome e e-mail de organizador com conta vinculada não podem ser alterados nesta operação." });
                organizador.Atualizar(
                    dto.Nome,
                    dto.Email,
                    dto.Telefone
                );

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException) { return Conflict(new { mensagem = "Registro duplicado ou alterado por outra operação." }); }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // DELETE: api/organizadores/1
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var organizador = await _context.Organizadores
                .FirstOrDefaultAsync(o => o.Id == id);

            if (organizador == null)
            {
                return NotFound(new
                {
                    mensagem = "Organizador não encontrado."
                });
            }

            bool possuiEventos = await _context.Eventos
                .AnyAsync(e => e.OrganizadorId == id);

            bool possuiUsuario = await _context.Usuarios
                .AnyAsync(u => u.OrganizadorId == id);

            if (possuiEventos || possuiUsuario)
            {
                return Conflict(new
                {
                    mensagem = "Não é possível excluir um organizador com eventos ou conta de usuário vinculada."
                });
            }

            try
            {
                _context.Organizadores.Remove(organizador);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict(new
                {
                    mensagem = "Registro vinculado ou alterado por outra operação."
                });
            }
        }

        private static OrganizadorResponseDTO MapearResposta(
            Organizador organizador)
        {
            return new OrganizadorResponseDTO
            {
                Id = organizador.Id,
                Nome = organizador.Nome,
                Email = organizador.Email,
                Telefone = organizador.Telefone
            };
        }
    }
}