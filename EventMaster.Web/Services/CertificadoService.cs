using System.Data;
using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using EventMaster.Web.DTOs.Certificado;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Web.Services;

public class CertificadoService
{
    private readonly EventMasterDbContext _context;

    public CertificadoService(
        EventMasterDbContext context)
    {
        _context = context;
    }

    public async Task<CertificadoResponseDTO> EmitirAsync(
        int participanteId,
        int eventoId)
    {
        try
        {
            await using var transacao =
                await _context.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var evento = await _context.Eventos
                .FirstOrDefaultAsync(e => e.Id == eventoId);

            if (evento == null)
            {
                throw new KeyNotFoundException(
                    "Evento não encontrado.");
            }

            var inscricao = await _context.Inscricoes
                .Include(i => i.Participante)
                .Include(i => i.Evento)
                .Include(i => i.Ingresso)
                    .ThenInclude(i => i!.CheckIn)
                        .ThenInclude(c => c!.Certificado)
                .FirstOrDefaultAsync(i =>
                    i.ParticipanteId == participanteId &&
                    i.EventoId == eventoId);

            if (inscricao == null)
            {
                throw new InvalidOperationException(
                    "Você não possui inscrição neste evento.");
            }

            if (inscricao.Status !=
                StatusInscricao.Confirmada)
            {
                throw new InvalidOperationException(
                    "A inscrição não está confirmada.");
            }

            if (inscricao.Ingresso == null)
            {
                throw new InvalidOperationException(
                    "Nenhum ingresso foi encontrado.");
            }

            if (inscricao.Ingresso.CheckIn == null)
            {
                throw new InvalidOperationException(
                    "O certificado somente pode ser emitido " +
                    "para participantes que realizaram check-in.");
            }

            if (inscricao.Ingresso.Status !=
                StatusIngresso.Utilizado)
            {
                throw new InvalidOperationException(
                    "A presença do participante não está confirmada.");
            }

            if (evento.Status == StatusEvento.Cancelado)
            {
                throw new InvalidOperationException(
                    "Não é possível emitir certificado " +
                    "para um evento cancelado.");
            }

            var checkIn = inscricao.Ingresso.CheckIn;

            if (checkIn.Certificado != null)
            {
                throw new InvalidOperationException(
                    "Já existe um certificado emitido " +
                    "para este evento.");
            }

            var certificado = Certificado.Criar(
                "Certificado de Participação",
                checkIn.Id);

            _context.Certificados.Add(certificado);

            await _context.SaveChangesAsync();

            var resposta = Mapear(certificado);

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
                "Não foi possível emitir o certificado. " +
                "Ele pode já ter sido emitido. " +
                "Consulte seus certificados ou tente novamente.",
                ex);
        }
        catch (SqlException ex)
            when (ex.Number == 1205)
        {
            throw new InvalidOperationException(
                "Outra solicitação está sendo processada. " +
                "Tente novamente.",
                ex);
        }
    }

    public async Task<List<CertificadoResponseDTO>>
        ListarMeusAsync(int participanteId)
    {
        var certificados = await ConsultaCompleta()
            .AsNoTracking()
            .Where(c =>
                c.CheckIn.Ingresso.Inscricao.ParticipanteId
                    == participanteId)
            .OrderByDescending(c => c.DataEmissao)
            .ToListAsync();

        return certificados
            .Select(Mapear)
            .ToList();
    }

    public async Task<CertificadoResponseDTO?>
        ObterMeuAsync(
            int id,
            int participanteId)
    {
        var certificado = await ConsultaCompleta()
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.Id == id &&
                c.CheckIn.Ingresso.Inscricao.ParticipanteId
                    == participanteId);

        return certificado == null
            ? null
            : Mapear(certificado);
    }

    public async Task<CertificadoValidacaoDTO?>
        ValidarAsync(string codigo)
    {
        codigo = codigo.Trim().ToUpperInvariant();

        var certificado = await ConsultaCompleta()
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.CodigoValidacao == codigo);

        if (certificado == null)
            return null;

        var ingresso = certificado.CheckIn.Ingresso;
        var inscricao = ingresso.Inscricao;

        var valido =
            ingresso.Status == StatusIngresso.Utilizado &&
            inscricao.Status == StatusInscricao.Confirmada &&
            inscricao.Evento.Status != StatusEvento.Cancelado;

        return new CertificadoValidacaoDTO
        {
            Valido = valido,

            CodigoValidacao =
                certificado.CodigoValidacao,

            Titulo =
                certificado.Titulo,

            NomeParticipante =
                inscricao.Participante.Nome,

            NomeEvento =
                inscricao.Evento.Nome,

            DataEmissao =
                certificado.DataEmissao,

            Mensagem = valido
                ? "Certificado autêntico e válido."
                : "Certificado não está válido."
        };
    }

    public async Task<List<CertificadoResponseDTO>>
        ListarPorEventoAsync(int eventoId)
    {
        var certificados = await ConsultaCompleta()
            .AsNoTracking()
            .Where(c =>
                c.CheckIn.Ingresso.Inscricao.EventoId
                    == eventoId)
            .OrderByDescending(c => c.DataEmissao)
            .ToListAsync();

        return certificados
            .Select(Mapear)
            .ToList();
    }

    private IQueryable<Certificado> ConsultaCompleta()
    {
        return _context.Certificados
            .Include(c => c.CheckIn)
                .ThenInclude(c => c.Ingresso)
                    .ThenInclude(i => i.Inscricao)
                        .ThenInclude(i => i.Evento)
            .Include(c => c.CheckIn)
                .ThenInclude(c => c.Ingresso)
                    .ThenInclude(i => i.Inscricao)
                        .ThenInclude(i => i.Participante);
    }

    private static CertificadoResponseDTO Mapear(
        Certificado certificado)
    {
        var checkIn = certificado.CheckIn;
        var inscricao = checkIn.Ingresso.Inscricao;
        var evento = inscricao.Evento;

        return new CertificadoResponseDTO
        {
            Id = certificado.Id,

            CodigoValidacao =
                certificado.CodigoValidacao,

            Titulo =
                certificado.Titulo,

            DataEmissao =
                certificado.DataEmissao,

            CheckInId =
                checkIn.Id,

            DataHoraEntrada =
                checkIn.DataHoraEntrada,

            ParticipanteId =
                inscricao.ParticipanteId,

            NomeParticipante =
                inscricao.Participante.Nome,

            EventoId =
                evento.Id,

            NomeEvento =
                evento.Nome,

            DataInicioEvento =
                evento.DataInicio,

            DataFimEvento =
                evento.DataFim
        };
    }
}