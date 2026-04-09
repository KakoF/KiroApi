using Microsoft.Extensions.Logging;
using MyApi.Application.Abstractions;
using MyApi.Domain.Events;

namespace MyApi.Application.EventHandlers;

public class ProductCreatedEventHandler(ILogger<ProductCreatedEventHandler> logger)
    : IDomainEventHandler<ProductCreatedEvent>
{
    public Task HandleAsync(ProductCreatedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Produto criado: Id={ProductId}, Nome={Name}, Preço={Price}",
            domainEvent.ProductId, domainEvent.Name, domainEvent.Price);

        return Task.CompletedTask;
    }
}
