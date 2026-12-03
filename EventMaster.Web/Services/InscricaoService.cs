using System.Data;
using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.Inscricao;
using EventMaster.Web.DTOs.Ingresso;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Services;

public class InscricaoService
{
    private readonly EventMasterDbContext _context;

    public InscricaoService(EventMasterDbContext context)
    {
        _context = context;
    }

    public async Task<InscricaoResponseDTO> RealizarAsync(
        int participanteId,
        InscricaoCreateDTO dto)
    {
        try
        {
            await using var transacao =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var participante = await _context.Participantes
                .FirstOrDefaultAsync(
                    p => p.Id == participanteId);

            if (participante == null)
                throw new KeyNotFoundException(
                    "Participante não encontrado.");

            var evento = await _context.Eventos
                .FirstOrDefaultAsync(
                    e => e.Id == dto.EventoId);

            if (evento == null)
                throw new KeyNotFoundException(
                    "Evento não encontrado.");

            if (evento.Status != StatusEvento.Publicado)
                throw new InvalidOperationException(
                    "O evento não está publicado.");

            if (evento.DataInicio <= DateTime.Now)
                throw new InvalidOperationException(
                    "O período de inscrições foi encerrado.");

            var lote = await _context.LotesIngresso
                .FirstOrDefaultAsync(l =>
                    l.Id == dto.LoteIngressoId &&
                    l.EventoId == evento.Id);

            if (lote == null)
                throw new KeyNotFoundException(
                    "Lote não encontrado para este evento.");

            var inscricaoExistente =
                await _context.Inscricoes.AnyAsync(i =>
                    i.ParticipanteId == participanteId &&
                    i.EventoId == evento.Id);

            if (inscricaoExistente)
                throw new InvalidOperationException(
                    "Você já possui uma inscrição neste evento.");

            if (lote.Preco != 0)
                throw new InvalidOperationException(
                    "Neste momento, somente inscrições " +
                    "em lotes gratuitos estão disponíveis.");

            var agora = DateTime.Now;

            if (!lote.Ativo)
                throw new InvalidOperationException(
                    "O lote está inativo.");

            if (agora < lote.DataInicio ||
                agora > lote.DataFim)
            {
                throw new InvalidOperationException(
                    "O lote está fora do período de vendas.");
            }

            if (lote.QuantidadeRestante <= 0)
                throw new InvalidOperationException(
                    "Não existem ingressos disponíveis neste lote.");

            var quantidadeInscritos =
                await _context.Inscricoes.CountAsync(i =>
                    i.EventoId == evento.Id &&
                    i.Status == StatusInscricao.Confirmada);

            if (quantidadeInscritos >= evento.Capacidade)
                throw new InvalidOperationException(
                    "O evento atingiu sua capacidade máxima.");

            // Registra a venda no lote.
            lote.RegistrarVenda();

            // Cria a inscrição.
            var inscricao = Inscricao.Criar(
                participante.Id,
                evento.Id,
                lote.Id);

            _context.Inscricoes.Add(inscricao);

            await _context.SaveChangesAsync();

            // Emite o ingresso utilizando o ID da inscrição.
            var ingresso = Ingresso.Criar(inscricao.Id);

            _context.Ingressos.Add(ingresso);

            await _context.SaveChangesAsync();

            var resposta = MapearInscricao(inscricao);

            // Confirma todas as operações.
            await transacao.CommitAsync();

            return resposta;
        }
        catch (DbUpdateException ex)
            when (ex.InnerException is SqlException sql &&
                  (sql.Number == 2601 ||
                   sql.Number == 2627 ||
                   sql.Number == 1205))
        {
            throw new InvalidOperationException(
                "Não foi possível concluir a inscrição. " +
                "Verifique se já existe uma inscrição " +
                "ou tente novamente.", ex);
        }
        catch (SqlException ex) when (ex.Number == 1205)
        {
            throw new InvalidOperationException(
                "Outra inscrição está sendo processada. " +
                "Tente novamente.", ex);
        }
    }

    public async Task<List<InscricaoResponseDTO>>
        ListarMinhasAsync(int participanteId)
    {
        var inscricoes = await ConsultaCompleta()
            .AsNoTracking()
            .Where(i => i.ParticipanteId == participanteId)
            .OrderByDescending(i => i.DataInscricao)
            .ToListAsync();

        return inscricoes
            .Select(i => MapearInscricao(i))
            .ToList();
    }

    public async Task<InscricaoResponseDTO?>
        ObterMinhaAsync(int id, int participanteId)
    {
        var inscricao = await ConsultaCompleta()
            .AsNoTracking()
            .FirstOrDefaultAsync(i =>
                i.Id == id &&
                i.ParticipanteId == participanteId);

        return inscricao == null
            ? null
            : MapearInscricao(inscricao);
    }

    public async Task<List<InscricaoResponseDTO>>
        ListarPorEventoAsync(int eventoId)
    {
        var inscricoes = await ConsultaCompleta()
            .AsNoTracking()
            .Where(i => i.EventoId == eventoId)
            .OrderByDescending(i => i.DataInscricao)
            .ToListAsync();

        return inscricoes
            .Select(i => MapearInscricao(
                i, incluirCodigoIngresso: false))
            .ToList();
    }

    private IQueryable<Inscricao> ConsultaCompleta()
    {
        return _context.Inscricoes
            .Include(i => i.Participante)
            .Include(i => i.Evento)
            .Include(i => i.LoteIngresso)
            .Include(i => i.Ingresso)
                .ThenInclude(i => i!.CheckIn);
    }

    public static InscricaoResponseDTO MapearInscricao(
        Inscricao inscricao,
        bool incluirCodigoIngresso = true)
    {
        return new InscricaoResponseDTO
        {
            Id = inscricao.Id,
            DataInscricao = inscricao.DataInscricao,
            Status = inscricao.Status,

            ParticipanteId = inscricao.ParticipanteId,
            NomeParticipante = inscricao.Participante.Nome,

            EventoId = inscricao.EventoId,
            NomeEvento = inscricao.Evento.Nome,

            LoteIngressoId = inscricao.LoteIngressoId,
            NomeLote = inscricao.LoteIngresso.Nome,
            Preco = inscricao.LoteIngresso.Preco,

            Ingresso = inscricao.Ingresso == null
                ? null
                : MapearIngresso(
                    inscricao.Ingresso,
                    incluirCodigoIngresso)
        };
    }

    public static IngressoResponseDTO MapearIngresso(
        Ingresso ingresso,
        bool incluirCodigo = true)
    {
        return new IngressoResponseDTO
        {
            Id = ingresso.Id,

            Codigo = incluirCodigo
                ? ingresso.Codigo
                : string.Empty,

            DataEmissao = ingresso.DataEmissao,
            Status = ingresso.Status,
            InscricaoId = ingresso.InscricaoId,

            EventoId = ingresso.Inscricao.EventoId,

            NomeEvento =
                ingresso.Inscricao.Evento.Nome,

            DataInicioEvento =
                ingresso.Inscricao.Evento.DataInicio,

            DataFimEvento =
                ingresso.Inscricao.Evento.DataFim,

            NomeParticipante =
                ingresso.Inscricao.Participante.Nome,

            NomeLote =
                ingresso.Inscricao.LoteIngresso.Nome,

            CheckInRealizado = ingresso.CheckIn != null
        };
    }
}