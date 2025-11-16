using System;

namespace EventPlanner.Domain.Events;

public abstract record DomainEvent(DateTime OccurredOn);
