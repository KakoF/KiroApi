using MyApi.Domain.Primitives;

namespace MyApi.Application.Abstractions;

public interface IDomainEventHandler<TEvent> where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default);
}
