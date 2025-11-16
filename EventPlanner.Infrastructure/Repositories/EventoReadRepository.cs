using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using EventPlanner.Application.Common.Interfaces;
using EventPlanner.Application.Eventos.GetEventById;
using EventPlanner.Domain.ValueObjects;
using EventPlanner.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPlanner.Infrastructure.Repositories;

public sealed class EventoReadRepository : IEventoReadRepository
{
    private readonly ApplicationDbContext _context;

    public EventoReadRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<EventoResponse?> GetByIdAsync(EventoId eventoId, CancellationToken cancellationToken = default)
    {
        return await _context.Eventos
            .AsNoTracking()
            .Where(e => e.EventoId == eventoId)
            .Select(e => new EventoResponse(
                e.EventoId.Value,
                e.Titulo,
                e.Fecha,
                e.Capacidad,
                e.EstaPublicado,
                e.Asistentes.Count))
            .FirstOrDefaultAsync(cancellationToken);
    }
}
