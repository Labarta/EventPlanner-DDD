using System.Threading;
using System.Threading.Tasks;
using EventPlanner.Domain.Aggregates.Evento;
using EventPlanner.Domain.ValueObjects;

namespace EventPlanner.Application.Common.Interfaces;

public interface IEventoRepository
{
    Task<Evento?> GetByIdAsync(EventoId eventoId, CancellationToken cancellationToken = default);

    Task AddAsync(Evento evento, CancellationToken cancellationToken = default);

    Task UpdateAsync(Evento evento, CancellationToken cancellationToken = default);
}
