using EventPlanner.Application.Common.Interfaces;
using EventPlanner.Domain.ValueObjects;

namespace EventPlanner.Application.Eventos.GetEventById;

public sealed record GetEventByIdQuery(EventoId EventoId) : IQuery<EventoResponse>;
