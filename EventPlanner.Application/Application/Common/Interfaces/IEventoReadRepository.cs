using System.Threading;
using System.Threading.Tasks;
using EventPlanner.Application.Eventos.GetEventById;
using EventPlanner.Domain.ValueObjects;

namespace EventPlanner.Application.Common.Interfaces;

public interface IEventoReadRepository
{
    Task<EventoResponse?> GetByIdAsync(EventoId eventoId, CancellationToken cancellationToken = default);
}
