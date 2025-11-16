using System;
using EventPlanner.Domain.ValueObjects;

namespace EventPlanner.Domain.Entities;

public sealed class Asistente
{
    private Asistente()
    {
    }

    private Asistente(UsuarioId usuarioId, DateTime registradoEn)
    {
        UsuarioId = usuarioId;
        RegistradoEn = registradoEn;
    }

    public UsuarioId UsuarioId { get; private set; }

    public DateTime RegistradoEn { get; private set; }

    public static Asistente Crear(UsuarioId usuarioId)
    {
        return new Asistente(usuarioId, DateTime.UtcNow);
    }
}
