using Microsoft.Extensions.Logging;
using MyApi.Application.Abstractions;
using MyApi.Domain.Events;

namespace MyApi.Application.EventHandlers;

public class StockDepletedEventHandler(ILogger<StockDepletedEventHandler> logger)
    : IDomainEventHandler<StockDepletedEvent>
{
    public Task HandleAsync(StockDepletedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        logger.LogWarning(
            "ESTOQUE ZERADO: Id={ProductId}, Produto={ProductName}",
            domainEvent.ProductId, domainEvent.ProductName);

        return Task.CompletedTask;
    }
}
