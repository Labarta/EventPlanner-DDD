using System.Threading;
using System.Threading.Tasks;
using EventPlanner.Application.Common.Interfaces;
using EventPlanner.Domain.Aggregates.Evento;
using EventPlanner.Domain.ValueObjects;
using EventPlanner.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Infrastructure.Repositories;

public sealed class EventoRepository : IEventoRepository
{
    private readonly ApplicationDbContext _context;

    public EventoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Evento?> GetByIdAsync(EventoId eventoId, CancellationToken cancellationToken = default)
    {
        return await _context.Eventos
            .Include(e => e.Asistentes)
            .FirstOrDefaultAsync(e => e.EventoId == eventoId, cancellationToken);
    }

    public async Task AddAsync(Evento evento, CancellationToken cancellationToken = default)
    {
        await _context.Eventos.AddAsync(evento, cancellationToken);
    }

    public Task UpdateAsync(Evento evento, CancellationToken cancellationToken = default)
    {
        _context.Eventos.Update(evento);
        return Task.CompletedTask;
    }
}
