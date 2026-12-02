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

    public DbSet<Evento> Eventos => Set<Evento>();
    public DbSet<Organizador> Organizadores => Set<Organizador>();
    public DbSet<LocalEvento> LocaisEvento => Set<LocalEvento>();
    public DbSet<CategoriaEvento> CategoriasEvento => Set<CategoriaEvento>();
    public DbSet<Palestrante> Palestrantes => Set<Palestrante>();
    public DbSet<EventoPalestrante> EventoPalestrantes
    => Set<EventoPalestrante>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Map each entity explicitly to the table names used by migrations.
        modelBuilder.Entity<Evento>().ToTable("Eventos");
        modelBuilder.Entity<Organizador>().ToTable("Organizadores");
        modelBuilder.Entity<LocalEvento>().ToTable("LocaisEvento");
        modelBuilder.Entity<CategoriaEvento>().ToTable("CategoriasEvento");
        modelBuilder.Entity<Palestrante>().ToTable("Palestrantes");
        modelBuilder.Entity<EventoPalestrante>()
            .ToTable("EventoPalestrante");

        modelBuilder.Entity<Evento>()
            .HasOne(e => e.Organizador)
            .WithMany(o => o.Eventos)
            .HasForeignKey(e => e.OrganizadorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Evento>()
            .HasOne(e => e.LocalEvento)
            .WithMany(l => l.Eventos)
            .HasForeignKey(e => e.LocalEventoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Evento>()
            .HasOne(e => e.CategoriaEvento)
            .WithMany(c => c.Eventos)
            .HasForeignKey(e => e.CategoriaEventoId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CategoriaEvento>()
            .HasIndex(c => c.Nome)
            .IsUnique();

        modelBuilder.Entity<Organizador>()
            .HasIndex(o => o.Email)
            .IsUnique();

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
    }


}
