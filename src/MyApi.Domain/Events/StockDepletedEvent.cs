using MyApi.Domain.Primitives;

namespace MyApi.Domain.Events;

public sealed record StockDepletedEvent(int ProductId, string ProductName) : IDomainEvent;
