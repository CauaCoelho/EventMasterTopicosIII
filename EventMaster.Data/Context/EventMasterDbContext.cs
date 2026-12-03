using EventMaster.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventMaster.Data.Context;

public class EventMasterDbContext : DbContext
{
    public EventMasterDbContext(
        DbContextOptions<EventMasterDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Organizador> Organizadores => Set<Organizador>();
    public DbSet<LocalEvento> LocaisEvento => Set<LocalEvento>();
    public DbSet<CategoriaEvento> CategoriasEvento => Set<CategoriaEvento>();
    public DbSet<Palestrante> Palestrantes => Set<Palestrante>();
    public DbSet<EventoPalestrante> EventoPalestrantes
        => Set<EventoPalestrante>();

    public DbSet<Participante> Participantes => Set<Participante>();
    public DbSet<LoteIngresso> LotesIngresso => Set<LoteIngresso>();
    public DbSet<Inscricao> Inscricoes => Set<Inscricao>();
    public DbSet<Ingresso> Ingressos => Set<Ingresso>();
    public DbSet<CheckIn> CheckIns => Set<CheckIn>();
    public DbSet<Certificado> Certificados => Set<Certificado>();
    public DbSet<Pagamento> Pagamentos => Set<Pagamento>();
    public DbSet<AvaliacaoEvento> AvaliacoesEvento => Set<AvaliacaoEvento>();
    public DbSet<FavoritoEvento> FavoritosEvento => Set<FavoritoEvento>();
    public DbSet<Notificacao> Notificacoes => Set<Notificacao>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Tabelas
        modelBuilder.Entity<Evento>().ToTable("Eventos");
        modelBuilder.Entity<Organizador>().ToTable("Organizadores");
        modelBuilder.Entity<LocalEvento>().ToTable("LocaisEvento");
        modelBuilder.Entity<CategoriaEvento>().ToTable("CategoriasEvento");
        modelBuilder.Entity<Palestrante>().ToTable("Palestrantes");
        modelBuilder.Entity<EventoPalestrante>()
            .ToTable("EventoPalestrante");

        modelBuilder.Entity<Participante>().ToTable("Participantes");
        modelBuilder.Entity<LoteIngresso>().ToTable("LotesIngresso");
        modelBuilder.Entity<Inscricao>().ToTable("Inscricoes");
        modelBuilder.Entity<Ingresso>().ToTable("Ingressos");
        modelBuilder.Entity<CheckIn>().ToTable("CheckIns");
        modelBuilder.Entity<Certificado>().ToTable("Certificados");
        modelBuilder.Entity<Pagamento>().ToTable("Pagamentos");
        modelBuilder.Entity<AvaliacaoEvento>().ToTable("AvaliacoesEvento");
        modelBuilder.Entity<FavoritoEvento>().ToTable("FavoritosEvento");
        modelBuilder.Entity<Notificacao>().ToTable("Notificacoes");

        // Evento -> Organizador (N:1)
        modelBuilder.Entity<Evento>()
            .HasOne(e => e.Organizador)
            .WithMany(o => o.Eventos)
            .HasForeignKey(e => e.OrganizadorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Evento -> Local (N:1)
        modelBuilder.Entity<Evento>()
            .HasOne(e => e.LocalEvento)
            .WithMany(l => l.Eventos)
            .HasForeignKey(e => e.LocalEventoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Evento -> Categoria (N:1)
        modelBuilder.Entity<Evento>()
            .HasOne(e => e.CategoriaEvento)
            .WithMany(c => c.Eventos)
            .HasForeignKey(e => e.CategoriaEventoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Categoria: nome único
        modelBuilder.Entity<CategoriaEvento>()
            .HasIndex(c => c.Nome)
            .IsUnique();

        // Organizador: e-mail único
        modelBuilder.Entity<Organizador>()
            .HasIndex(o => o.Email)
            .IsUnique();

        // Evento <-> Palestrante
        modelBuilder.Entity<EventoPalestrante>()
            .HasOne(ep => ep.Evento)
            .WithMany(e => e.EventoPalestrante)
            .HasForeignKey(ep => ep.EventoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EventoPalestrante>()
            .HasOne(ep => ep.Palestrante)
            .WithMany(p => p.EventoPalestrante)
            .HasForeignKey(ep => ep.PalestranteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<EventoPalestrante>()
            .HasIndex(ep => new { ep.EventoId, ep.PalestranteId })
            .IsUnique();

        // Participante: e-mail único
        modelBuilder.Entity<Participante>()
            .HasIndex(p => p.Email)
            .IsUnique();

        // Participante: CPF único quando informado
        modelBuilder.Entity<Participante>()
            .HasIndex(p => p.CPF)
            .IsUnique()
            .HasFilter("[CPF] IS NOT NULL");

        // Evento -> Lotes (1:N)
        modelBuilder.Entity<LoteIngresso>()
            .HasOne(l => l.Evento)
            .WithMany()
            .HasForeignKey(l => l.EventoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<LoteIngresso>()
            .Property(l => l.Preco)
            .HasPrecision(10, 2);

        // Inscrição -> Participante (N:1)
        modelBuilder.Entity<Inscricao>()
            .HasOne(i => i.Participante)
            .WithMany(p => p.Inscricoes)
            .HasForeignKey(i => i.ParticipanteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Inscrição -> Evento (N:1)
        modelBuilder.Entity<Inscricao>()
            .HasOne(i => i.Evento)
            .WithMany()
            .HasForeignKey(i => i.EventoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Inscrição -> Lote (N:1)
        modelBuilder.Entity<Inscricao>()
            .HasOne(i => i.LoteIngresso)
            .WithMany(l => l.Inscricoes)
            .HasForeignKey(i => i.LoteIngressoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Impede inscrições duplicadas para o mesmo evento
        modelBuilder.Entity<Inscricao>()
            .HasIndex(i => new { i.ParticipanteId, i.EventoId })
            .IsUnique();

        // Inscrição -> Ingresso (1:1)
        modelBuilder.Entity<Ingresso>()
            .HasOne(i => i.Inscricao)
            .WithOne(i => i.Ingresso)
            .HasForeignKey<Ingresso>(i => i.InscricaoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Ingresso>()
            .HasIndex(i => i.Codigo)
            .IsUnique();

        // Ingresso -> Check-in (1:1)
        modelBuilder.Entity<CheckIn>()
            .HasOne(c => c.Ingresso)
            .WithOne(i => i.CheckIn)
            .HasForeignKey<CheckIn>(c => c.IngressoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Certificado -> Check-in (1:1)
        modelBuilder.Entity<Certificado>()
            .HasOne(c => c.CheckIn)
            .WithOne(c => c.Certificado)
            .HasForeignKey<Certificado>(c => c.CheckInId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Certificado>()
            .HasIndex(c => c.CodigoValidacao)
            .IsUnique();

        // Usuário: e-mail único
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.Email)
            .IsUnique();

        // Usuário -> Participante (1:1 opcional)
        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Participante)
            .WithOne()
            .HasForeignKey<Usuario>(u => u.ParticipanteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Usuário -> Organizador (1:1 opcional)
        modelBuilder.Entity<Usuario>()
            .HasOne(u => u.Organizador)
            .WithOne()
            .HasForeignKey<Usuario>(u => u.OrganizadorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Um participante ou organizador só pode estar vinculado a uma conta de usuário.
        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.ParticipanteId)
            .IsUnique()
            .HasFilter("[ParticipanteId] IS NOT NULL");

        modelBuilder.Entity<Usuario>()
            .HasIndex(u => u.OrganizadorId)
            .IsUnique()
            .HasFilter("[OrganizadorId] IS NOT NULL");

        // Pagamento -> Inscrição (1:N)
        modelBuilder.Entity<Pagamento>()
            .HasOne(p => p.Inscricao)
            .WithMany(i => i.Pagamentos)
            .HasForeignKey(p => p.InscricaoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Pagamento>()
            .Property(p => p.Valor)
            .HasPrecision(10, 2);

        // Avaliação -> Participante (N:1)
        modelBuilder.Entity<AvaliacaoEvento>()
            .HasOne(a => a.Participante)
            .WithMany()
            .HasForeignKey(a => a.ParticipanteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Avaliação -> Evento (N:1)
        modelBuilder.Entity<AvaliacaoEvento>()
            .HasOne(a => a.Evento)
            .WithMany()
            .HasForeignKey(a => a.EventoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Um participante só pode avaliar um evento uma vez.
        modelBuilder.Entity<AvaliacaoEvento>()
            .HasIndex(a => new { a.ParticipanteId, a.EventoId })
            .IsUnique();

        // Favorito -> Participante (N:1)
        modelBuilder.Entity<FavoritoEvento>()
            .HasOne(f => f.Participante)
            .WithMany()
            .HasForeignKey(f => f.ParticipanteId)
            .OnDelete(DeleteBehavior.Restrict);

        // Favorito -> Evento (N:1)
        modelBuilder.Entity<FavoritoEvento>()
            .HasOne(f => f.Evento)
            .WithMany()
            .HasForeignKey(f => f.EventoId)
            .OnDelete(DeleteBehavior.Restrict);

        // Um participante não pode favoritar o mesmo evento duas vezes.
        modelBuilder.Entity<FavoritoEvento>()
            .HasIndex(f => new { f.ParticipanteId, f.EventoId })
            .IsUnique();

        // Notificação -> Usuário (N:1)
        modelBuilder.Entity<Notificacao>()
            .HasOne(n => n.Usuario)
            .WithMany()
            .HasForeignKey(n => n.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        // Índice para facilitar a consulta das notificações de um usuário.
        modelBuilder.Entity<Notificacao>()
            .HasIndex(n => new { n.UsuarioId, n.DataCriacao });
    }
}