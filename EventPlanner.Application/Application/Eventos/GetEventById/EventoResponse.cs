using System;

namespace EventPlanner.Application.Eventos.GetEventById;

public sealed record EventoResponse(
    Guid EventoId,
    string Titulo,
    DateTime Fecha,
    int Capacidad,
    bool EstaPublicado,
    int AsistentesRegistrados);
