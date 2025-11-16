using System;
using System.Threading;
using System.Threading.Tasks;
using EventPlanner.Application.Common.Interfaces;

namespace EventPlanner.Application.Eventos.GetEventById;

public sealed class GetEventByIdQueryHandler : IQueryHandler<GetEventByIdQuery, EventoResponse>
{
    private readonly IEventoReadRepository _eventoReadRepository;

    public GetEventByIdQueryHandler(IEventoReadRepository eventoReadRepository)
    {
        _eventoReadRepository = eventoReadRepository ?? throw new ArgumentNullException(nameof(eventoReadRepository));
    }

    public async Task<EventoResponse> Handle(GetEventByIdQuery query, CancellationToken cancellationToken = default)
    {
        EventoResponse? evento = await _eventoReadRepository.GetByIdAsync(query.EventoId, cancellationToken);

        if (evento is null)
        {
            throw new InvalidOperationException($"El evento con id {query.EventoId} no existe.");
        }

        return evento;
    }
}
