using System;
using EventPlanner.Domain.ValueObjects;

namespace EventPlanner.Domain.Events;

public sealed record AsistenteRegistradoEvent(
    EventoId EventoId,
    UsuarioId UsuarioId,
    DateTime RegistradoEn) : DomainEvent(RegistradoEn);
