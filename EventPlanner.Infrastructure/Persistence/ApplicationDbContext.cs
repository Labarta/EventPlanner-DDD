using EventPlanner.Application.Common.Interfaces;
using EventPlanner.Domain.Aggregates.Evento;
using EventPlanner.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Infrastructure.Persistence;

public sealed class ApplicationDbContext : DbContext, IUnitOfWork
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Evento> Eventos { get; set; } = null!;

    public DbSet<Asistente> Asistentes { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Las configuraciones específicas de las entidades se agregarán aquí más adelante.
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return base.SaveChangesAsync(cancellationToken);
    }
}
