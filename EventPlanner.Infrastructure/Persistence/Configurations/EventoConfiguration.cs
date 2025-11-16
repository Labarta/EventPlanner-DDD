using EventPlanner.Domain.Aggregates.Evento;
using EventPlanner.Domain.Entities;
using EventPlanner.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventPlanner.Infrastructure.Persistence.Configurations;

public sealed class EventoConfiguration : IEntityTypeConfiguration<Evento>
{
    public void Configure(EntityTypeBuilder<Evento> builder)
    {
        builder.ToTable("Eventos");

        builder.HasKey(e => e.EventoId);

        builder.Property(e => e.EventoId)
            .HasConversion(
                eventoId => eventoId.Value,
                value => EventoId.Create(value))
            .ValueGeneratedNever();

        builder.Property(e => e.Titulo)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(e => e.Fecha)
            .IsRequired();

        builder.Property(e => e.Capacidad)
            .IsRequired();

        builder.Property(e => e.EstaPublicado)
            .IsRequired();

        builder.Ignore(e => e.DomainEvents);

        builder.HasMany(e => e.Asistentes)
            .WithOne()
            .HasForeignKey("EventoId")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(e => e.Asistentes)
            .HasField("_asistentes")
            .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
