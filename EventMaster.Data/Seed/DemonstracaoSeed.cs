using System.Data;
using EventMaster.Data.Context;
using EventMaster.Domain.Entities;
using EventMaster.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Data.Seed;

public static class DemonstracaoSeed
{
    public static async Task InicializarAsync(
        EventMasterDbContext context,
        Func<Usuario, string, string> gerarHash,
        string senhaParticipante)
    {
        await using var transacao =
            await context.Database.BeginTransactionAsync(
                IsolationLevel.Serializable);

        // 1. ORGANIZADOR

        var organizador = await context.Organizadores
            .FirstOrDefaultAsync(o =>
                o.Email == "organizador@eventmaster.com");

        if (organizador == null)
        {
            throw new InvalidOperationException(
                "Execute o UsuarioSeed antes do DemonstracaoSeed.");
        }

        // 2. PARTICIPANTES

        await GarantirParticipanteAsync(
            context,
            gerarHash,
            "Ana Martins",
            "ana.demo@eventmaster.com",
            "63999991001",
            senhaParticipante);

        await GarantirParticipanteAsync(
            context,
            gerarHash,
            "Bruno Santos",
            "bruno.demo@eventmaster.com",
            "63999991002",
            senhaParticipante);

        await GarantirParticipanteAsync(
            context,
            gerarHash,
            "Carla Oliveira",
            "carla.demo@eventmaster.com",
            "63999991003",
            senhaParticipante);

        // 3. CATEGORIAS

        var categoriaTecnologia =
            await GarantirCategoriaAsync(
                context,
                "[DEMO] Tecnologia",
                "Eventos relacionados à tecnologia e inovação.");

        var categoriaEducacao =
            await GarantirCategoriaAsync(
                context,
                "[DEMO] Educação",
                "Workshops, cursos e atividades educacionais.");

        // 4. LOCAIS

        var localConferencia =
            await GarantirLocalAsync(
                context,
                "[DEMO] Centro de Convenções",
                "Avenida JK",
                "100",
                "Auditório Principal",
                "Centro",
                "Palmas",
                "TO",
                "77001-000",
                200);

        var localWorkshop =
            await GarantirLocalAsync(
                context,
                "[DEMO] Laboratório de Tecnologia",
                "Avenida JK",
                "200",
                "Laboratório 01",
                "Centro",
                "Palmas",
                "TO",
                "77001-000",
                60);

        // 5. PALESTRANTES

        var palestranteRicardo =
            await GarantirPalestranteAsync(
                context,
                "Ricardo Almeida",
                "ricardo.palestrante@eventmaster.com",
                "Inteligência Artificial");

        var palestranteFernanda =
            await GarantirPalestranteAsync(
                context,
                "Fernanda Lima",
                "fernanda.palestrante@eventmaster.com",
                "Engenharia de Software");

        var palestranteMarcos =
            await GarantirPalestranteAsync(
                context,
                "Marcos Ribeiro",
                "marcos.palestrante@eventmaster.com",
                "Desenvolvimento Web");

        // 6. EVENTO PRINCIPAL

        var agora = DateTime.Now;

        var conferencia =
            await GarantirEventoAsync(
                context,
                "[DEMO] Conferência de Tecnologia",
                "Evento de demonstração do fluxo de inscrição, " +
                "emissão de ingresso, QR Code, check-in " +
                "e certificados do EventMaster.",
                agora.AddHours(1),
                agora.AddHours(5),
                100,
                organizador.Id,
                localConferencia.Id,
                categoriaTecnologia.Id);

        await GarantirLoteAsync(
            context,
            conferencia,
            "[DEMO] Lote Gratuito - Conferência",
            50);

        await GarantirApresentacaoAsync(
            context,
            conferencia,
            palestranteRicardo,
            "Inteligência Artificial e o Futuro",
            conferencia.DataInicio,
            conferencia.DataInicio.AddHours(1));

        await GarantirApresentacaoAsync(
            context,
            conferencia,
            palestranteFernanda,
            "Boas Práticas em Engenharia de Software",
            conferencia.DataInicio.AddHours(1),
            conferencia.DataInicio.AddHours(2));

        await PublicarSePossivelAsync(
            context,
            conferencia);

        // 7. EVENTO SECUNDÁRIO

        var inicioWorkshop =
            agora.Date.AddDays(7).AddHours(8);

        var workshop =
            await GarantirEventoAsync(
                context,
                "[DEMO] Workshop de Desenvolvimento",
                "Workshop prático de desenvolvimento web " +
                "utilizando tecnologias modernas.",
                inicioWorkshop,
                inicioWorkshop.AddHours(4),
                40,
                organizador.Id,
                localWorkshop.Id,
                categoriaEducacao.Id);

        await GarantirLoteAsync(
            context,
            workshop,
            "[DEMO] Lote Gratuito - Workshop",
            30);

        await GarantirApresentacaoAsync(
            context,
            workshop,
            palestranteMarcos,
            "Desenvolvimento Web com ASP.NET Core",
            workshop.DataInicio,
            workshop.DataInicio.AddHours(2));

        await PublicarSePossivelAsync(
            context,
            workshop);

        // 8. FINALIZAÇÃO

        await context.SaveChangesAsync();

        await transacao.CommitAsync();
    }

    // PARTICIPANTES E USUÁRIOS

    private static async Task GarantirParticipanteAsync(
        EventMasterDbContext context,
        Func<Usuario, string, string> gerarHash,
        string nome,
        string email,
        string telefone,
        string senha)
    {
        var participante = await context.Participantes
            .FirstOrDefaultAsync(p => p.Email == email);

        var usuario = await context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == email);

        if (usuario != null)
        {
            if (participante == null ||
                usuario.Perfil != PerfilUsuario.Participante ||
                usuario.ParticipanteId != participante.Id)
            {
                throw new InvalidOperationException(
                    $"O e-mail {email} já está vinculado " +
                    "a um cadastro incompatível.");
            }

            return;
        }

        if (participante == null)
        {
            participante = Participante.Criar(
                nome,
                email,
                telefone,
                null);

            context.Participantes.Add(participante);

            await context.SaveChangesAsync();
        }

        var participanteVinculado =
            await context.Usuarios.AnyAsync(u =>
                u.ParticipanteId == participante.Id);

        if (participanteVinculado)
        {
            throw new InvalidOperationException(
                $"O participante {email} já possui outro usuário.");
        }

        usuario = Usuario.Criar(
            participante.Nome,
            email,
            "TEMPORARIO",
            PerfilUsuario.Participante,
            participanteId: participante.Id);

        usuario.AtualizarSenha(
            gerarHash(usuario, senha));

        context.Usuarios.Add(usuario);

        await context.SaveChangesAsync();
    }

    // CATEGORIAS

    private static async Task<CategoriaEvento>
        GarantirCategoriaAsync(
            EventMasterDbContext context,
            string nome,
            string descricao)
    {
        var categoria = await context.CategoriasEvento
            .FirstOrDefaultAsync(c => c.Nome == nome);

        if (categoria != null)
            return categoria;

        categoria = CategoriaEvento.Criar(
            nome,
            descricao);

        context.CategoriasEvento.Add(categoria);

        await context.SaveChangesAsync();

        return categoria;
    }

    // LOCAIS

    private static async Task<LocalEvento>
        GarantirLocalAsync(
            EventMasterDbContext context,
            string nome,
            string logradouro,
            string numero,
            string complemento,
            string bairro,
            string cidade,
            string estado,
            string cep,
            int capacidade)
    {
        var local = await context.LocaisEvento
            .FirstOrDefaultAsync(l => l.Nome == nome);

        if (local != null)
            return local;

        local = LocalEvento.Criar(
            nome,
            logradouro,
            numero,
            complemento,
            bairro,
            cidade,
            estado,
            cep,
            capacidade);

        context.LocaisEvento.Add(local);

        await context.SaveChangesAsync();

        return local;
    }

    // PALESTRANTES

    private static async Task<Palestrante>
        GarantirPalestranteAsync(
            EventMasterDbContext context,
            string nome,
            string email,
            string especialidade)
    {
        var palestrante = await context.Palestrantes
            .FirstOrDefaultAsync(p => p.Email == email);

        if (palestrante != null)
            return palestrante;

        palestrante = Palestrante.Criar(
            nome,
            email,
            especialidade);

        context.Palestrantes.Add(palestrante);

        await context.SaveChangesAsync();

        return palestrante;
    }

    // EVENTOS

    private static async Task<Evento>
        GarantirEventoAsync(
            EventMasterDbContext context,
            string nome,
            string descricao,
            DateTime dataInicio,
            DateTime dataFim,
            int capacidade,
            int organizadorId,
            int localEventoId,
            int categoriaEventoId)
    {
        var evento = await context.Eventos
            .FirstOrDefaultAsync(e =>
                e.Nome == nome &&
                e.OrganizadorId == organizadorId);

        if (evento != null)
            return evento;

        evento = Evento.Criar(
            nome,
            descricao,
            dataInicio,
            dataFim,
            capacidade,
            organizadorId,
            localEventoId,
            categoriaEventoId);

        context.Eventos.Add(evento);

        await context.SaveChangesAsync();

        return evento;
    }

    // LOTES DE INGRESSOS

    private static async Task GarantirLoteAsync(
        EventMasterDbContext context,
        Evento evento,
        string nome,
        int quantidade)
    {
        var loteExiste = await context.LotesIngresso
            .AnyAsync(l =>
                l.EventoId == evento.Id &&
                l.Nome == nome);

        if (loteExiste)
            return;

        if (evento.Status != StatusEvento.Rascunho &&
            evento.Status != StatusEvento.Publicado)
        {
            return;
        }

        var agora = DateTime.Now;

        var inicioVenda = agora.AddDays(-1);

        var fimVenda = evento.DataInicio.AddMinutes(-5);

        if (fimVenda <= agora)
            return;

        var quantidadeComprometida =
            await context.LotesIngresso
                .Where(l => l.EventoId == evento.Id)
                .SumAsync(l =>
                    l.Ativo
                        ? l.QuantidadeDisponivel
                        : l.QuantidadeVendida);

        if (quantidadeComprometida + quantidade >
            evento.Capacidade)
        {
            throw new InvalidOperationException(
                "O lote de demonstração excede " +
                "a capacidade do evento.");
        }

        var lote = LoteIngresso.Criar(
            nome,
            0m,
            quantidade,
            inicioVenda,
            fimVenda,
            evento.Id);

        context.LotesIngresso.Add(lote);

        await context.SaveChangesAsync();
    }

    // ASSOCIAÇÃO EVENTO E PALESTRANTE

    private static async Task GarantirApresentacaoAsync(
        EventMasterDbContext context,
        Evento evento,
        Palestrante palestrante,
        string tema,
        DateTime dataInicio,
        DateTime dataFim)
    {
        var associacaoExiste =
            await context.EventoPalestrantes
                .AnyAsync(ep =>
                    ep.EventoId == evento.Id &&
                    ep.PalestranteId == palestrante.Id);

        if (associacaoExiste)
            return;

        if (evento.Status != StatusEvento.Rascunho)
            return;

        if (dataInicio < evento.DataInicio ||
            dataFim > evento.DataFim)
        {
            throw new InvalidOperationException(
                "A apresentação deve ocorrer " +
                "dentro do período do evento.");
        }

        var apresentacao = EventoPalestrante.Criar(
            evento.Id,
            palestrante.Id,
            tema,
            dataInicio,
            dataFim);

        context.EventoPalestrantes.Add(apresentacao);

        await context.SaveChangesAsync();
    }

    // PUBLICAÇÃO

    private static async Task PublicarSePossivelAsync(
        EventMasterDbContext context,
        Evento evento)
    {
        if (evento.Status != StatusEvento.Rascunho)
            return;

        var agora = DateTime.Now;

        if (evento.DataInicio <= agora)
            return;

        var loteDisponivel =
            await context.LotesIngresso.AnyAsync(l =>
                l.EventoId == evento.Id &&
                l.Ativo &&
                l.QuantidadeVendida <
                    l.QuantidadeDisponivel &&
                l.DataFim > agora &&
                l.DataFim <= evento.DataInicio);

        if (!loteDisponivel)
            return;

        evento.Publicar();

        await context.SaveChangesAsync();
    }
}