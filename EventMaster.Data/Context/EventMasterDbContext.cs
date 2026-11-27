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

    public DbSet<Evento> Eventos { get; set; }
}
