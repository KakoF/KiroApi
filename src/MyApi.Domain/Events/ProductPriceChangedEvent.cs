using MyApi.Domain.Primitives;

namespace MyApi.Domain.Events;

public sealed record ProductPriceChangedEvent(int ProductId, decimal OldPrice, decimal NewPrice) : IDomainEvent;
