using System;
using System.Threading;
using System.Threading.Tasks;
using EventPlanner.Application.Common.Interfaces;
using EventPlanner.Domain.Aggregates.Evento;

namespace EventPlanner.Application.Eventos.RegisterAttendee;

public sealed class RegisterAttendeeCommandHandler : ICommandHandler<RegisterAttendeeCommand>
{
    private readonly IEventoRepository _eventoRepository;

    public RegisterAttendeeCommandHandler(IEventoRepository eventoRepository)
    {
        _eventoRepository = eventoRepository ?? throw new ArgumentNullException(nameof(eventoRepository));
    }

    public async Task Handle(RegisterAttendeeCommand command, CancellationToken cancellationToken = default)
    {
        Evento? evento = await _eventoRepository.GetByIdAsync(command.EventoId, cancellationToken);

        if (evento is null)
        {
            throw new InvalidOperationException($"El evento con id {command.EventoId} no existe.");
        }

        evento.RegistrarAsistente(command.UsuarioId);

        await _eventoRepository.UpdateAsync(evento, cancellationToken);
    }
}
