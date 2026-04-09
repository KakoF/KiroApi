using Microsoft.Extensions.Logging;
using MyApi.Application.Abstractions;
using MyApi.Domain.Events;

namespace MyApi.Application.EventHandlers;

public class ProductPriceChangedEventHandler(ILogger<ProductPriceChangedEventHandler> logger)
    : IDomainEventHandler<ProductPriceChangedEvent>
{
    public Task HandleAsync(ProductPriceChangedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        logger.LogInformation(
            "Preço alterado: Id={ProductId}, De={OldPrice} Para={NewPrice}",
            domainEvent.ProductId, domainEvent.OldPrice, domainEvent.NewPrice);

        return Task.CompletedTask;
    }
}
