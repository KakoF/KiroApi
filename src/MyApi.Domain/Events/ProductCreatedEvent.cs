using MyApi.Domain.Primitives;

namespace MyApi.Domain.Events;

public sealed record ProductCreatedEvent(int ProductId, string Name, decimal Price) : IDomainEvent;
