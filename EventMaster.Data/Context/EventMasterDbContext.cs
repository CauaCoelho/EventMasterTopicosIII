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


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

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
    }


}
