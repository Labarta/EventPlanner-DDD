using System;
using System.Collections.Generic;
using System.Linq;
using EventPlanner.Domain.Entities;
using EventPlanner.Domain.Events;
using EventPlanner.Domain.ValueObjects;

namespace EventPlanner.Domain.Aggregates.Evento;

public sealed class Evento
{
    private readonly List<Asistente> _asistentes = new();
    private readonly List<DomainEvent> _domainEvents = new();

    private Evento()
    {
    }

    private Evento(EventoId eventoId, string titulo, DateTime fecha, int capacidad)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ArgumentException("El título es requerido.", nameof(titulo));
        }

        if (capacidad <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacidad), "La capacidad debe ser mayor que cero.");
        }

        EventoId = eventoId;
        Titulo = titulo;
        Fecha = fecha;
        Capacidad = capacidad;
    }

    public EventoId EventoId { get; private set; }

    public string Titulo { get; private set; } = string.Empty;

    public DateTime Fecha { get; private set; }

    public int Capacidad { get; private set; }

    public bool EstaPublicado { get; private set; }

    public IReadOnlyList<Asistente> Asistentes => _asistentes.AsReadOnly();

    public IReadOnlyCollection<DomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    public static Evento Crear(EventoId eventoId, string titulo, DateTime fecha, int capacidad)
    {
        return new Evento(eventoId, titulo, fecha, capacidad);
    }

    public void Publicar()
    {
        if (Fecha <= DateTime.UtcNow)
        {
            throw new InvalidOperationException("No se puede publicar un evento en el pasado.");
        }

        if (EstaPublicado)
        {
            throw new InvalidOperationException("El evento ya está publicado.");
        }

        EstaPublicado = true;
    }

    public void RegistrarAsistente(UsuarioId usuarioId)
    {
        if (!EstaPublicado)
        {
            throw new InvalidOperationException("No se puede registrar a un evento que no está publicado.");
        }

        if (Fecha <= DateTime.UtcNow)
        {
            throw new InvalidOperationException("No se puede registrar a un evento que ya pasó.");
        }

        if (_asistentes.Count >= Capacidad)
        {
            throw new InvalidOperationException("El evento está lleno.");
        }

        if (_asistentes.Any(a => a.UsuarioId == usuarioId))
        {
            throw new InvalidOperationException("El usuario ya está registrado en este evento.");
        }

        var asistente = Asistente.Crear(usuarioId);
        _asistentes.Add(asistente);

        var domainEvent = new AsistenteRegistradoEvent(EventoId, usuarioId, asistente.RegistradoEn);
        _domainEvents.Add(domainEvent);
    }

    public void ClearDomainEvents() => _domainEvents.Clear();
}
