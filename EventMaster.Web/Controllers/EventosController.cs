using System.Data;
using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.Evento;
using EventMaster.Web.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EventosController : ControllerBase
    {
        private readonly EventMasterDbContext _context;
        private readonly UsuarioAtualService _usuarioAtual;

        public EventosController(
            EventMasterDbContext context,
            UsuarioAtualService usuarioAtual)
        {
            _context = context;
            _usuarioAtual = usuarioAtual;
        }

        // GET: api/eventos
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var eventos = await _context.Eventos
                .AsNoTracking()
                .Where(e => e.Status == StatusEvento.Publicado && e.DataFim > DateTime.Now)
                .OrderBy(e => e.DataInicio)
                .ToListAsync();

            return Ok(eventos.Select(MapearResposta));
        }

        // GET: api/eventos/1
        [AllowAnonymous]
        [HttpGet("{id:int}")]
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

            if (evento.Status != StatusEvento.Publicado &&
                !await _usuarioAtual.PodeGerenciarEventoAsync(id))
            {
                return NotFound(new
                {
                    mensagem = "Evento não encontrado."
                });
            }

            return Ok(MapearResposta(evento));
        }

        // GET: api/eventos/meus
        [Authorize(Roles = "Organizador,Administrador")]
        [HttpGet("meus")]
        public async Task<IActionResult> MeusEventos()
        {
            var usuario = await _usuarioAtual.ObterAsync();

            if (usuario == null)
                return Unauthorized();

            var consulta = _context.Eventos.AsNoTracking();

            if (usuario.Perfil == PerfilUsuario.Organizador)
            {
                if (!usuario.OrganizadorId.HasValue)
                    return Forbid();

                consulta = consulta.Where(
                    e => e.OrganizadorId ==
                         usuario.OrganizadorId.Value);
            }

            var eventos = await consulta
                .OrderBy(e => e.DataInicio)
                .ToListAsync();

            return Ok(eventos.Select(MapearResposta));
        }

        // POST: api/eventos
        [Authorize(Roles = "Organizador,Administrador")]
        [HttpPost]
        public async Task<IActionResult> Criar(EventoCreateDTO dto)
        {
            var usuario = await _usuarioAtual.ObterAsync();

            if (usuario == null)
                return Unauthorized();

            if (usuario.Perfil == PerfilUsuario.Organizador &&
                usuario.OrganizadorId != dto.OrganizadorId)
            {
                return Forbid();
            }

            try
            {
                var erro = await ValidarRelacionamentosAsync(
                    dto.OrganizadorId,
                    dto.LocalEventoId,
                    dto.CategoriaEventoId,
                    dto.Capacidade);

                if (erro != null)
                    return BadRequest(new { mensagem = erro });

                var evento = Evento.Criar(
                    dto.Nome,
                    dto.Descricao,
                    dto.DataInicio,
                    dto.DataFim,
                    dto.Capacidade,
                    dto.OrganizadorId,
                    dto.LocalEventoId,
                    dto.CategoriaEventoId);

                _context.Eventos.Add(evento);
                await _context.SaveChangesAsync();

                return CreatedAtAction(
                    nameof(ObterPorId),
                    new { id = evento.Id },
                    MapearResposta(evento));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    mensagem = ex.Message
                });
            }
        }

        // PUT: api/eventos/1
        [Authorize(Roles = "Organizador,Administrador")]
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Atualizar(
            int id,
            EventoUpdateDTO dto)
        {
            await using var transacao =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evento == null)
                return NotFound(new
                {
                    mensagem = "Evento não encontrado."
                });

            if (!await _usuarioAtual.PodeGerenciarEventoAsync(id))
                return Forbid();

            var usuario = await _usuarioAtual.ObterAsync();

            if (usuario == null)
                return Unauthorized();

            if (usuario.Perfil == PerfilUsuario.Organizador &&
                usuario.OrganizadorId != dto.OrganizadorId)
            {
                return Forbid();
            }

            try
            {
                var erro = await ValidarRelacionamentosAsync(
                    dto.OrganizadorId,
                    dto.LocalEventoId,
                    dto.CategoriaEventoId,
                    dto.Capacidade);

                if (erro != null)
                    return BadRequest(new { mensagem = erro });

                // Verifica a quantidade de ingressos
                // comprometida pelos lotes do evento.
                var quantidadeReservada =
                    await _context.LotesIngresso
                        .Where(l => l.EventoId == id)
                        .SumAsync(l => l.Ativo
                            ? l.QuantidadeDisponivel
                            : l.QuantidadeVendida);

                if (dto.Capacidade < quantidadeReservada)
                {
                    return BadRequest(new
                    {
                        mensagem =
                            "A capacidade não pode ser inferior " +
                            "à quantidade de ingressos reservada."
                    });
                }

                // Impede que o evento seja antecipado
                // para uma data incompatível com os lotes.
                var lotesIncompativeis =
                    await _context.LotesIngresso
                        .AnyAsync(l =>
                            l.EventoId == id &&
                            l.Ativo &&
                            l.DataFim > dto.DataInicio);

                if (lotesIncompativeis)
                {
                    return BadRequest(new
                    {
                        mensagem =
                            "A nova data do evento é incompatível " +
                            "com o período de vendas dos lotes."
                    });
                }

                // Garante que as apresentações permaneçam
                // dentro do período de realização do evento.
                var palestrasIncompativeis =
                    await _context.EventoPalestrantes
                        .AnyAsync(ep =>
                            ep.EventoId == id &&
                            (ep.DataInicio < dto.DataInicio ||
                             ep.DataFim > dto.DataFim));

                if (palestrasIncompativeis)
                {
                    return BadRequest(new
                    {
                        mensagem =
                            "As novas datas são incompatíveis " +
                            "com a programação do evento."
                    });
                }

                evento.Atualizar(
                    dto.Nome,
                    dto.Descricao,
                    dto.DataInicio,
                    dto.DataFim,
                    dto.Capacidade,
                    dto.OrganizadorId,
                    dto.LocalEventoId,
                    dto.CategoriaEventoId);

                await _context.SaveChangesAsync();
                await transacao.CommitAsync();

                return NoContent();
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
                        "Não foi possível atualizar o evento. " +
                        "Verifique os dados e tente novamente."
                });
            }
        }

        // PATCH: api/eventos/1/publicar
        [Authorize(Roles = "Organizador,Administrador")]
        [HttpPatch("{id:int}/publicar")]
        public async Task<IActionResult> Publicar(int id)
        {
            await using var transacao =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evento == null)
                return NotFound(new
                {
                    mensagem = "Evento não encontrado."
                });

            if (!await _usuarioAtual.PodeGerenciarEventoAsync(id))
                return Forbid();

            try
            {
                var agora = DateTime.Now;

                // Verifica se existe pelo menos um lote
                // ativo, válido e com ingressos disponíveis.
                var possuiLote = await _context.LotesIngresso
                    .AnyAsync(l =>
                        l.EventoId == id &&
                        l.Ativo &&
                        l.QuantidadeDisponivel >
                            l.QuantidadeVendida &&
                        l.DataFim > agora &&
                        l.DataFim <= evento.DataInicio);

                if (!possuiLote)
                {
                    return Conflict(new
                    {
                        mensagem =
                            "Cadastre pelo menos um lote ativo " +
                            "e válido antes de publicar o evento."
                    });
                }

                evento.Publicar();

                await _context.SaveChangesAsync();
                await transacao.CommitAsync();

                return Ok(MapearResposta(evento));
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
                        "Não foi possível publicar o evento."
                });
            }
        }

        // DELETE: api/eventos/1
        [Authorize(Roles = "Organizador,Administrador")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var usuario = await _usuarioAtual.ObterAsync();

            if (usuario == null)
                return Unauthorized();

            await using var transacao =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == id);

            if (evento == null)
                return NotFound(new
                {
                    mensagem = "Evento não encontrado."
                });

            if (!await _usuarioAtual.PodeGerenciarEventoAsync(id))
                return Forbid();

            if (evento.Status == StatusEvento.Publicado && evento.DataInicio <= DateTime.Now && evento.DataFim > DateTime.Now)
                return Conflict(new { mensagem = "Não é possível excluir um evento em andamento." });
            if (await _context.Inscricoes.AnyAsync(i => i.EventoId == id) ||
                await _context.AvaliacoesEvento.AnyAsync(a => a.EventoId == id) ||
                await _context.FavoritosEvento.AnyAsync(f => f.EventoId == id) ||
                await _context.LotesIngresso.AnyAsync(l => l.EventoId == id && l.QuantidadeVendida > 0))
                return Conflict(new { mensagem = "Evento com histórico vinculado. Preserve o registro ou cancele o evento futuro." });
            try
            {
                // Apenas configurações sem histórico de participação são removidas.
                await _context.EventoPalestrantes.Where(ep => ep.EventoId == id).ExecuteDeleteAsync();
                await _context.LotesIngresso.Where(l => l.EventoId == id).ExecuteDeleteAsync();
                _context.Eventos.Remove(evento);
                await _context.SaveChangesAsync();
                await transacao.CommitAsync();
                return NoContent();
            }
            catch (DbUpdateException)
            {
                return Conflict(new { mensagem = "Não foi possível excluir: existem vínculos ou alterações concorrentes." });
            }
        }

        [Authorize(Roles = "Organizador,Administrador")]
        [HttpPatch("{id:int}/cancelar")]
        public async Task<IActionResult> Cancelar(int id)
        {
            await using var transacao = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var evento = await _context.Eventos.FirstOrDefaultAsync(e => e.Id == id);
            if (evento == null) return NotFound(new { mensagem = "Evento não encontrado." });
            if (!await _usuarioAtual.PodeGerenciarEventoAsync(id)) return Forbid();
            if (await _context.CheckIns.AnyAsync(c => c.Ingresso.Inscricao.EventoId == id) ||
                await _context.Ingressos.AnyAsync(i => i.Inscricao.EventoId == id && i.Status == StatusIngresso.Utilizado))
                return Conflict(new { mensagem = "Evento com presença registrada não pode ser cancelado." });
            if (await _context.Pagamentos.AnyAsync(p => p.Inscricao.EventoId == id && (p.Status == StatusPagamento.Aprovado || p.Status == StatusPagamento.Pendente)))
                return Conflict(new { mensagem = "Resolva os pagamentos pendentes ou aprovados antes de cancelar." });
            try
            {
                evento.Cancelar();
                var inscricoes = await _context.Inscricoes.Include(i => i.Ingresso).Where(i => i.EventoId == id).ToListAsync();
                foreach (var inscricao in inscricoes)
                {
                    if (inscricao.Status != StatusInscricao.Cancelada) inscricao.Cancelar();
                    if (inscricao.Ingresso != null && inscricao.Ingresso.Status != StatusIngresso.Cancelado) inscricao.Ingresso.Cancelar();
                }
                var lotes = await _context.LotesIngresso.Where(l => l.EventoId == id).ToListAsync();
                foreach (var lote in lotes) lote.Desativar();
                await _context.SaveChangesAsync();
                await transacao.CommitAsync();
                return Ok(MapearResposta(evento));
            }
            catch (InvalidOperationException ex) { return Conflict(new { mensagem = ex.Message }); }
            catch (DbUpdateException) { return Conflict(new { mensagem = "Não foi possível cancelar o evento." }); }
        }

        [Authorize(Roles = "Organizador,Administrador")]
        [HttpPatch("{id:int}/encerrar")]
        public async Task<IActionResult> Encerrar(int id)
        {
            await using var transacao = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);
            var evento = await _context.Eventos.FirstOrDefaultAsync(e => e.Id == id);
            if (evento == null) return NotFound(new { mensagem = "Evento não encontrado." });
            if (!await _usuarioAtual.PodeGerenciarEventoAsync(id)) return Forbid();
            try
            {
                evento.Encerrar();
                var lotes = await _context.LotesIngresso.Where(l => l.EventoId == id).ToListAsync();
                foreach (var lote in lotes) lote.Desativar();
                await _context.SaveChangesAsync();
                await transacao.CommitAsync();
                return Ok(MapearResposta(evento));
            }
            catch (InvalidOperationException ex) { return Conflict(new { mensagem = ex.Message }); }
            catch (DbUpdateException) { return Conflict(new { mensagem = "Não foi possível encerrar o evento." }); }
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