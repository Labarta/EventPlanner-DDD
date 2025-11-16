using EventPlanner.Application.Common.Interfaces;
using EventPlanner.Domain.ValueObjects;

namespace EventPlanner.Application.Eventos.RegisterAttendee;

public sealed record RegisterAttendeeCommand(EventoId EventoId, UsuarioId UsuarioId) : ICommand;
