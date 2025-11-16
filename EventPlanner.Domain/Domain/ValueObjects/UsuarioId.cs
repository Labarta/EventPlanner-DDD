using System;

namespace EventPlanner.Domain.ValueObjects;

public readonly record struct UsuarioId(Guid Value)
{
    public static UsuarioId Create(Guid value)
    {
        if (value == Guid.Empty)
        {
            throw new ArgumentException("El identificador del usuario no puede ser vacío.", nameof(value));
        }

        return new UsuarioId(value);
    }

    public static UsuarioId CreateUnique() => new(Guid.NewGuid());

    public override string ToString() => Value.ToString();
}
