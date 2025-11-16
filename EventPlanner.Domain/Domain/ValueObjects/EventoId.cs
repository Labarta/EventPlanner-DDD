using System;

namespace EventPlanner.Domain.ValueObjects;

public readonly record struct EventoId(Guid Value)
{
    public static EventoId Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("El identificador del evento no puede ser vacío.", nameof(value));
        }

        return new EventoId(value);
    }

    public static EventoId CreateUnique() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}
